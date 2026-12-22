using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using KhoHang_V1.Models;

namespace KhoHang_V1.DAL
{
    public static class TransactionDAL
    {
        public static async Task RecordStockMovementAsync(string sku, string type, int quantity, string actorUsername)
        {
            string normalizedSku = (sku ?? string.Empty).Trim();
            string normalizedType = (type ?? string.Empty).Trim().ToUpperInvariant();
            string normalizedActor = (actorUsername ?? string.Empty).Trim();

            if (normalizedSku.Length == 0)
            {
                throw new ArgumentException("Mã SKU không được để trống.", nameof(sku));
            }

            if (normalizedType != TransactionType.In && normalizedType != TransactionType.Out)
            {
                throw new ArgumentException("Loại giao dịch không hợp lệ.", nameof(type));
            }

            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Số lượng phải lớn hơn 0.");
            }

            if (normalizedActor.Length == 0)
            {
                throw new ArgumentException("Tài khoản thực hiện không được để trống.", nameof(actorUsername));
            }

            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        int productId;
                        int currentStock;

                        const string selectSql = "SELECT PId, ISNULL(PStock, 0) FROM ProductTbl WITH (UPDLOCK, ROWLOCK) WHERE PSKU = @sku";
                        using (SqlCommand selectCmd = new SqlCommand(selectSql, conn, tx))
                        {
                            selectCmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                            selectCmd.Parameters.Add("@sku", SqlDbType.VarChar, 50).Value = normalizedSku;

                            using (SqlDataReader reader = await selectCmd.ExecuteReaderAsync(CommandBehavior.SingleRow).ConfigureAwait(false))
                            {
                                if (!await reader.ReadAsync().ConfigureAwait(false))
                                {
                                    throw new InvalidOperationException("Không tìm thấy sản phẩm với mã SKU: " + normalizedSku);
                                }

                                productId = reader.GetInt32(0);
                                currentStock = reader.GetInt32(1);
                            }
                        }

                        if (normalizedType == TransactionType.Out && currentStock < quantity)
                        {
                            throw new InvalidOperationException("Tồn kho không đủ để xuất.");
                        }

                        int newStock = normalizedType == TransactionType.In
                            ? checked(currentStock + quantity)
                            : currentStock - quantity;

                        const string updateSql = "UPDATE ProductTbl SET PStock = @newStock WHERE PId = @pid";
                        using (SqlCommand updateCmd = new SqlCommand(updateSql, conn, tx))
                        {
                            updateCmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                            updateCmd.Parameters.Add("@newStock", SqlDbType.Int).Value = newStock;
                            updateCmd.Parameters.Add("@pid", SqlDbType.Int).Value = productId;
                            await updateCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        }

                        const string insertSql = "INSERT INTO TransactionTbl (TProductId, TType, TQuantity, TDate, TUser) VALUES (@pid, @type, @qty, GETDATE(), @user)";
                        using (SqlCommand insertCmd = new SqlCommand(insertSql, conn, tx))
                        {
                            insertCmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                            insertCmd.Parameters.Add("@pid", SqlDbType.Int).Value = productId;
                            insertCmd.Parameters.Add("@type", SqlDbType.VarChar, 10).Value = normalizedType;
                            insertCmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;
                            insertCmd.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = normalizedActor;
                            await insertCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static async Task<DataTable> GetTransactionsAsync(string skuFilter = null, string typeFilter = null, int maxRows = 500)
        {
            if (maxRows <= 0)
            {
                maxRows = 500;
            }

            bool hasSkuFilter = !string.IsNullOrWhiteSpace(skuFilter);
            string normalizedType = (typeFilter ?? string.Empty).Trim().ToUpperInvariant();
            bool hasTypeFilter = normalizedType == TransactionType.In || normalizedType == TransactionType.Out;

            string sql = @"SELECT TOP (@maxRows) t.TId, p.PSKU, p.PName, t.TType, t.TQuantity, t.TDate, t.TUser
FROM TransactionTbl t
INNER JOIN ProductTbl p ON p.PId = t.TProductId
WHERE 1 = 1";

            if (hasSkuFilter)
            {
                sql += " AND p.PSKU LIKE @sku";
            }

            if (hasTypeFilter)
            {
                sql += " AND t.TType = @type";
            }

            sql += " ORDER BY t.TDate DESC, t.TId DESC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@maxRows", SqlDbType.Int).Value = maxRows;
                    if (hasSkuFilter)
                    {
                        cmd.Parameters.Add("@sku", SqlDbType.VarChar, 52).Value = "%" + skuFilter.Trim() + "%";
                    }
                    if (hasTypeFilter)
                    {
                        cmd.Parameters.Add("@type", SqlDbType.VarChar, 10).Value = normalizedType;
                    }

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }
    }
}

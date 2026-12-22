using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using KhoHang_V1.Models;

namespace KhoHang_V1.DAL
{
    public class ProductDAL
    {
        private sealed class ExistingProduct
        {
            public int ProductId { get; }
            public int Stock { get; set; }

            public ExistingProduct(int productId, int stock)
            {
                ProductId = productId;
                Stock = stock;
            }
        }

        private static object DbValueOrNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        public static async Task<DataTable> GetAllProductsAsync(int maxRows = 1000)
        {
            if (maxRows <= 0)
            {
                maxRows = 1000;
            }

            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "SELECT TOP (@maxRows) PSKU, PName, PCategory, PLocation, PStock FROM ProductTbl ORDER BY PId DESC";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@maxRows", SqlDbType.Int).Value = maxRows;
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public static async Task<DataTable> GetCategoriesAsync()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "SELECT DISTINCT PCategory FROM ProductTbl WHERE PCategory IS NOT NULL AND LTRIM(RTRIM(PCategory)) <> '' ORDER BY PCategory";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public static async Task<bool> SkuExistsAsync(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
            {
                return false;
            }

            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "SELECT TOP 1 1 FROM ProductTbl WHERE PSKU = @sku";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@sku", SqlDbType.VarChar, 50).Value = sku.Trim();
                    object result = await cmd.ExecuteScalarAsync().ConfigureAwait(false);
                    return result != null && result != DBNull.Value;
                }
            }
        }

        public static async Task AddProductAsync(string sku, string name, string category, string location, int qty)
        {
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "INSERT INTO ProductTbl (PSKU, PName, PCategory, PLocation, PStock) VALUES (@sku, @name, @cat, @loc, @qty)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@sku", SqlDbType.VarChar, 50).Value = (sku ?? string.Empty).Trim();
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = (name ?? string.Empty).Trim();
                    cmd.Parameters.Add("@cat", SqlDbType.NVarChar, 50).Value = DbValueOrNull(category);
                    cmd.Parameters.Add("@loc", SqlDbType.VarChar, 50).Value = DbValueOrNull(location);
                    cmd.Parameters.Add("@qty", SqlDbType.Int).Value = qty;
                    await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
        }

        public static async Task<int> UpdateProductAsync(string sku, string name, string category, string location, int qty)
        {
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "UPDATE ProductTbl SET PName = @name, PCategory = @cat, PLocation = @loc, PStock = @qty WHERE PSKU = @sku";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@sku", SqlDbType.VarChar, 50).Value = (sku ?? string.Empty).Trim();
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = (name ?? string.Empty).Trim();
                    cmd.Parameters.Add("@cat", SqlDbType.NVarChar, 50).Value = DbValueOrNull(category);
                    cmd.Parameters.Add("@loc", SqlDbType.VarChar, 50).Value = DbValueOrNull(location);
                    cmd.Parameters.Add("@qty", SqlDbType.Int).Value = qty;
                    return await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
        }

        public static async Task<int> DeleteProductsBatchAsync(IEnumerable<string> skus)
        {
            if (skus == null)
            {
                return 0;
            }

            int totalDeleted = 0;
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        const string sql = "DELETE FROM ProductTbl WHERE PSKU = @sku";
                        using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
                        {
                            cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                            SqlParameter skuParam = cmd.Parameters.Add("@sku", SqlDbType.VarChar, 50);

                            foreach (string rawSku in skus)
                            {
                                if (string.IsNullOrWhiteSpace(rawSku))
                                {
                                    continue;
                                }

                                skuParam.Value = rawSku.Trim();
                                totalDeleted += await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                            }
                        }

                        tx.Commit();
                        return totalDeleted;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public static async Task<DataTable> SearchProductsAsync(string keyword, string category, int maxRows = 1000)
        {
            if (maxRows <= 0)
            {
                maxRows = 1000;
            }

            bool filterCategory = !string.IsNullOrWhiteSpace(category) && category != "Tất cả";
            string sql = "SELECT TOP (@maxRows) PSKU, PName, PCategory, PLocation, PStock FROM ProductTbl WHERE PName LIKE @keyword";
            if (filterCategory)
            {
                sql += " AND PCategory = @category";
            }
            sql += " ORDER BY PId DESC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@maxRows", SqlDbType.Int).Value = maxRows;
                    cmd.Parameters.Add("@keyword", SqlDbType.NVarChar, 102).Value = "%" + (keyword ?? string.Empty).Trim() + "%";
                    if (filterCategory)
                    {
                        cmd.Parameters.Add("@category", SqlDbType.NVarChar, 50).Value = category.Trim();
                    }

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public static async Task<DataTable> GetLowStockAsync(int threshold = 5, int maxRows = 1000)
        {
            if (maxRows <= 0)
            {
                maxRows = 1000;
            }

            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "SELECT TOP (@maxRows) PSKU, PName, PCategory, PLocation, PStock FROM ProductTbl WHERE PStock <= @threshold ORDER BY PStock ASC";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@maxRows", SqlDbType.Int).Value = maxRows;
                    cmd.Parameters.Add("@threshold", SqlDbType.Int).Value = threshold;
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                    {
                        dt.Load(reader);
                    }
                }
            }
            return dt;
        }

        public static async Task<CsvImportSummary> ImportBatchAsync(DataTable previewTable, string actorUsername)
        {
            CsvImportSummary summary = new CsvImportSummary();
            if (previewTable == null || previewTable.Rows.Count == 0)
            {
                return summary;
            }

            string normalizedActor = (actorUsername ?? string.Empty).Trim();
            if (normalizedActor.Length == 0)
            {
                throw new ArgumentException("Tài khoản thực hiện không được để trống.", nameof(actorUsername));
            }

            bool hasSkuCol = previewTable.Columns.Contains("PSKU");
            bool hasNameCol = previewTable.Columns.Contains("PName");
            bool hasCategoryCol = previewTable.Columns.Contains("PCategory");
            bool hasLocationCol = previewTable.Columns.Contains("PLocation");
            bool hasStockCol = previewTable.Columns.Contains("PStock");

            if (!hasSkuCol || !hasStockCol)
            {
                summary.SkippedCount = previewTable.Rows.Count;
                return summary;
            }

            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        Dictionary<string, ExistingProduct> existingMap = await LoadExistingProductsMapAsync(conn, tx).ConfigureAwait(false);

                        const string updateStockSql = "UPDATE ProductTbl SET PStock = PStock + @qty WHERE PId = @pid";
                        const string insertProductSql = "INSERT INTO ProductTbl (PSKU, PName, PCategory, PLocation, PStock) OUTPUT INSERTED.PId VALUES (@sku, @name, @cat, @loc, @qty)";
                        const string insertTxSql = "INSERT INTO TransactionTbl (TProductId, TType, TQuantity, TDate, TUser) VALUES (@pid, @type, @qty, GETDATE(), @user)";

                        using (SqlCommand updateStockCmd = new SqlCommand(updateStockSql, conn, tx))
                        using (SqlCommand insertProductCmd = new SqlCommand(insertProductSql, conn, tx))
                        using (SqlCommand insertTxCmd = new SqlCommand(insertTxSql, conn, tx))
                        {
                            updateStockCmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                            SqlParameter updQtyParam = updateStockCmd.Parameters.Add("@qty", SqlDbType.Int);
                            SqlParameter updPidParam = updateStockCmd.Parameters.Add("@pid", SqlDbType.Int);

                            insertProductCmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                            SqlParameter insSkuParam = insertProductCmd.Parameters.Add("@sku", SqlDbType.VarChar, 50);
                            SqlParameter insNameParam = insertProductCmd.Parameters.Add("@name", SqlDbType.NVarChar, 100);
                            SqlParameter insCatParam = insertProductCmd.Parameters.Add("@cat", SqlDbType.NVarChar, 50);
                            SqlParameter insLocParam = insertProductCmd.Parameters.Add("@loc", SqlDbType.VarChar, 50);
                            SqlParameter insQtyParam = insertProductCmd.Parameters.Add("@qty", SqlDbType.Int);

                            insertTxCmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                            SqlParameter txPidParam = insertTxCmd.Parameters.Add("@pid", SqlDbType.Int);
                            insertTxCmd.Parameters.Add("@type", SqlDbType.VarChar, 10).Value = TransactionType.In;
                            SqlParameter txQtyParam = insertTxCmd.Parameters.Add("@qty", SqlDbType.Int);
                            insertTxCmd.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = normalizedActor;

                            foreach (DataRow row in previewTable.Rows)
                            {
                                string sku = GetCellText(row, "PSKU");
                                if (sku.Length == 0)
                                {
                                    summary.SkippedCount++;
                                    continue;
                                }

                                int qty;
                                if (!TryParseNonNegativeInt(row["PStock"], out qty))
                                {
                                    summary.SkippedCount++;
                                    continue;
                                }

                                ExistingProduct existing;
                                if (existingMap.TryGetValue(sku, out existing))
                                {
                                    if (qty > 0)
                                    {
                                        updQtyParam.Value = qty;
                                        updPidParam.Value = existing.ProductId;
                                        await updateStockCmd.ExecuteNonQueryAsync().ConfigureAwait(false);

                                        txPidParam.Value = existing.ProductId;
                                        txQtyParam.Value = qty;
                                        await insertTxCmd.ExecuteNonQueryAsync().ConfigureAwait(false);

                                        existing.Stock += qty;
                                    }

                                    summary.MergedCount++;
                                }
                                else
                                {
                                    string name = hasNameCol ? GetCellText(row, "PName") : string.Empty;
                                    if (name.Length == 0)
                                    {
                                        summary.SkippedCount++;
                                        continue;
                                    }

                                    string category = hasCategoryCol ? GetCellText(row, "PCategory") : null;
                                    string location = hasLocationCol ? GetCellText(row, "PLocation") : null;

                                    insSkuParam.Value = sku;
                                    insNameParam.Value = name;
                                    insCatParam.Value = DbValueOrNull(category);
                                    insLocParam.Value = DbValueOrNull(location);
                                    insQtyParam.Value = qty;

                                    int newProductId = Convert.ToInt32(await insertProductCmd.ExecuteScalarAsync().ConfigureAwait(false));

                                    if (qty > 0)
                                    {
                                        txPidParam.Value = newProductId;
                                        txQtyParam.Value = qty;
                                        await insertTxCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                                    }

                                    existingMap[sku] = new ExistingProduct(newProductId, qty);
                                    summary.AddedCount++;
                                }
                            }
                        }

                        tx.Commit();
                        return summary;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private static async Task<Dictionary<string, ExistingProduct>> LoadExistingProductsMapAsync(SqlConnection conn, SqlTransaction tx)
        {
            Dictionary<string, ExistingProduct> map = new Dictionary<string, ExistingProduct>(StringComparer.OrdinalIgnoreCase);
            const string sql = "SELECT PId, PSKU, ISNULL(PStock, 0) FROM ProductTbl WITH (UPDLOCK, HOLDLOCK)";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false))
                {
                    while (await reader.ReadAsync().ConfigureAwait(false))
                    {
                        int pid = reader.GetInt32(0);
                        string sku = reader.GetString(1).Trim();
                        int stock = reader.GetInt32(2);
                        if (!map.ContainsKey(sku))
                        {
                            map[sku] = new ExistingProduct(pid, stock);
                        }
                    }
                }
            }
            return map;
        }

        private static string GetCellText(DataRow row, string columnName)
        {
            object value = row[columnName];
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }
            return value.ToString().Trim();
        }

        private static bool TryParseNonNegativeInt(object value, out int result)
        {
            result = 0;
            if (value == null || value == DBNull.Value)
            {
                return false;
            }

            if (value is int intVal)
            {
                if (intVal < 0)
                {
                    return false;
                }
                result = intVal;
                return true;
            }

            string text = value.ToString().Trim();
            if (int.TryParse(text, out int parsed) && parsed >= 0)
            {
                result = parsed;
                return true;
            }

            return false;
        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using KhoHang_V1.Common;
using KhoHang_V1.Models;

namespace KhoHang_V1.DAL
{
    public class AccountDAL
    {
        public static async Task<UserSession> AuthenticateAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return null;
            }

            string normalizedUsername = username.Trim();
            string dbUsername = null;
            string storedPassword = null;
            string fullName = null;
            string role = null;
            bool isLocked = false;

            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);

                const string selectSql = "SELECT Username, Password, FullName, UserRole, IsLocked FROM UsersTbl WHERE Username = @user";
                using (SqlCommand cmd = new SqlCommand(selectSql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = normalizedUsername;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow).ConfigureAwait(false))
                    {
                        if (!await reader.ReadAsync().ConfigureAwait(false))
                        {
                            return null;
                        }

                        dbUsername = reader.GetString(0);
                        storedPassword = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        fullName = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                        role = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                        isLocked = !reader.IsDBNull(4) && reader.GetBoolean(4);
                    }
                }

                bool needsUpgrade;
                bool isValid = PasswordHasher.VerifyPassword(password, storedPassword, out needsUpgrade);
                if (!isValid)
                {
                    return null;
                }

                if (isLocked)
                {
                    throw new InvalidOperationException("Tài khoản của bạn đã bị khóa. Liên hệ Admin.");
                }

                if (needsUpgrade)
                {
                    string upgradedHash = PasswordHasher.HashPassword(password);
                    const string upgradeSql = "UPDATE UsersTbl SET Password = @pass WHERE Username = @user";
                    using (SqlCommand upgradeCmd = new SqlCommand(upgradeSql, conn))
                    {
                        upgradeCmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                        upgradeCmd.Parameters.Add("@pass", SqlDbType.VarChar, 256).Value = upgradedHash;
                        upgradeCmd.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = dbUsername;
                        await upgradeCmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                    }
                }
            }

            return new UserSession(dbUsername, fullName, UserRoleExtensions.Parse(role));
        }

        public static async Task<DataTable> GetAllUsersAsync()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "SELECT Username, FullName, UserRole, IsLocked FROM UsersTbl ORDER BY Username ASC";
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

        public static async Task<bool> UserExistsAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "SELECT TOP 1 1 FROM UsersTbl WHERE Username = @user";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = username.Trim();
                    object result = await cmd.ExecuteScalarAsync().ConfigureAwait(false);
                    return result != null && result != DBNull.Value;
                }
            }
        }

        public static async Task AddUserAsync(string username, string password, string fullName, string role)
        {
            string hashedPassword = PasswordHasher.HashPassword(password);

            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "INSERT INTO UsersTbl (Username, Password, FullName, UserRole, IsLocked) VALUES (@user, @pass, @name, @role, 0)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = (username ?? string.Empty).Trim();
                    cmd.Parameters.Add("@pass", SqlDbType.VarChar, 256).Value = hashedPassword;
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = (fullName ?? string.Empty).Trim();
                    cmd.Parameters.Add("@role", SqlDbType.VarChar, 20).Value = (role ?? string.Empty).Trim();
                    await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
        }

        public static async Task UpdateUserAsync(string username, string fullName, string role, string newPassword)
        {
            bool updatePassword = !string.IsNullOrWhiteSpace(newPassword);
            string sql = updatePassword
                ? "UPDATE UsersTbl SET FullName = @name, UserRole = @role, Password = @pass WHERE Username = @user"
                : "UPDATE UsersTbl SET FullName = @name, UserRole = @role WHERE Username = @user";

            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = (username ?? string.Empty).Trim();
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = (fullName ?? string.Empty).Trim();
                    cmd.Parameters.Add("@role", SqlDbType.VarChar, 20).Value = (role ?? string.Empty).Trim();
                    if (updatePassword)
                    {
                        cmd.Parameters.Add("@pass", SqlDbType.VarChar, 256).Value = PasswordHasher.HashPassword(newPassword);
                    }
                    await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
        }

        public static async Task ToggleLockUserAsync(string username)
        {
            using (SqlConnection conn = DbConfig.CreateConnection())
            {
                await conn.OpenAsync().ConfigureAwait(false);
                const string sql = "UPDATE UsersTbl SET IsLocked = CASE WHEN IsLocked = 1 THEN 0 ELSE 1 END WHERE Username = @user";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.CommandTimeout = DbConfig.DefaultCommandTimeoutSeconds;
                    cmd.Parameters.Add("@user", SqlDbType.VarChar, 50).Value = (username ?? string.Empty).Trim();
                    await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }
        }
    }
}

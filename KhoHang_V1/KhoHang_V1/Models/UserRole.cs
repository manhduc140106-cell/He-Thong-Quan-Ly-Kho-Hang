namespace KhoHang_V1.Models
{
    public enum UserRole
    {
        Sales = 0,
        ThuKho = 1,
        Admin = 2
    }

    public static class UserRoleExtensions
    {
        public static UserRole Parse(string rawRole)
        {
            string normalized = (rawRole ?? string.Empty).Trim().ToLowerInvariant();
            switch (normalized)
            {
                case "admin":
                    return UserRole.Admin;
                case "thukho":
                    return UserRole.ThuKho;
                case "sales":
                    return UserRole.Sales;
                default:
                    return UserRole.Sales;
            }
        }

        public static string ToDbString(this UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    return "Admin";
                case UserRole.ThuKho:
                    return "ThuKho";
                default:
                    return "Sales";
            }
        }

        public static string ToDisplayName(this UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    return "Quản trị viên";
                case UserRole.ThuKho:
                    return "Thủ kho";
                default:
                    return "Bán hàng";
            }
        }
    }
}

namespace KhoHang_V1.Models
{
    public static class Permissions
    {
        public static bool CanManageAccounts(UserRole role) => role == UserRole.Admin;

        public static bool CanEditProducts(UserRole role) =>
            role == UserRole.Admin || role == UserRole.ThuKho;

        public static bool CanImportStock(UserRole role) =>
            role == UserRole.Admin || role == UserRole.ThuKho;

        public static bool CanExportStock(UserRole role) =>
            role == UserRole.Admin || role == UserRole.ThuKho || role == UserRole.Sales;

        public static bool CanImportCsv(UserRole role) =>
            role == UserRole.Admin || role == UserRole.ThuKho;

        public static bool CanExportCsv(UserRole role) =>
            role == UserRole.Admin || role == UserRole.ThuKho || role == UserRole.Sales;

        public static bool CanViewTransactions(UserRole role) =>
            role == UserRole.Admin || role == UserRole.ThuKho;
    }
}

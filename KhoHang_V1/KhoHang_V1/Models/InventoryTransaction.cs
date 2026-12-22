using System;

namespace KhoHang_V1.Models
{
    public static class TransactionType
    {
        public const string In = "IN";
        public const string Out = "OUT";
    }

    public class InventoryTransaction
    {
        public int TId { get; set; }
        public int TProductId { get; set; }
        public string PSKU { get; set; }
        public string PName { get; set; }
        public string TType { get; set; }
        public int TQuantity { get; set; }
        public DateTime TDate { get; set; }
        public string TUser { get; set; }
    }

    public class CsvImportSummary
    {
        public int AddedCount { get; set; }
        public int MergedCount { get; set; }
        public int SkippedCount { get; set; }
    }
}

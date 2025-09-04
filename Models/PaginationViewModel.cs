namespace InventoryManagement.Models
{
    public class PaginationViewModel<T>
    {
        public List<T> Data { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public Warehouse FilterModel { get; set; } // 用于保持筛选条件

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public float TotalTicketQuantity { get; set; } // 本月实际销售产品总数量（用于计算总销售数量）
        public float? TotalProductQuantity { get; set; } // 本月实际销售产品总数量（用于计算总销售数量）
        public int TotalCount { get; set; }
        public float? TotalInquantity { get; set; }
        public int CurrentPage { get; set; }
    }
}

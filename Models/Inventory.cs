using SqlSugar;

namespace InventoryManagement.Models
{
    public class Inventory
    {
        public int Id { get; set; }
        [SugarColumn(ColumnDataType = "date")] // SqlSugar特性
        public DateOnly? Date { get; set; }
        public string Company { get; set; }
        public string Material { get; set; }
        public string Specs { get; set; }
        public string Unit { get; set; }
        public string Classify { get; set; }
        public string Quantity { get; set; }
        public string Amount { get; set; }
        public string Inquantity { get; set; }
        public string Inamount { get; set; }
        public string Outquantity { get; set; }
        public string Outamount { get; set; }
        public string Materialquantity { get; set; }
        public string Materialamount { get; set; }
        public string Lastquantity { get; set; }
        public string Lastamount { get; set; }
        public string Receiptno { get; set; }
        public string Productno { get; set; }
        public DateTime Lasttime { get; set; } = DateTime.Now;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string CompanyType { get; set; }
        public string Type { get; set; }
        public DateTime ImportDate { get; set; }
    }

    public class Ticket
    {
        [SugarColumn(IsPrimaryKey = true)]
        public int Id { get; set; }
        public string P1 { get; set; }
        public string P2 { get; set; }
        public string P3 { get; set; }
        public string P4 { get; set; }
        public string P5 { get; set; }
        public string P6 { get; set; }
        public string P7 { get; set; }
        public string P8 { get; set; }
        public string P9 { get; set; }
        public string P10 { get; set; }
        public string P11 { get; set; }
        public string P12 { get; set; }
        public string P13 { get; set; }
        public string P14 { get; set; }
        public float P15 { get; set; }
        public float? P16 { get; set; }
        public float? P17 { get; set; }
        public string P18 { get; set; }
        public float? P19 { get; set; }
        public string P20 { get; set; }
        public string P21 { get; set; }
        public string P22 { get; set; }
        public string P23 { get; set; }
        public string P24 { get; set; }
        public string P25 { get; set; }
        public string P26 { get; set; }
        public string P27 { get; set; }
        public string CompanyType { get; set; }
        public DateTime ImportDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ProductFlg { get; set; }
    }
    public class Ticketcomplete
    {
        [SugarColumn(IsPrimaryKey = true)]
        public int Id { get; set; }
        public string P1 { get; set; }
        public string P2 { get; set; }
        public string P3 { get; set; }
        public string P4 { get; set; }
        public string P5 { get; set; }
        public string P6 { get; set; }
        public string P7 { get; set; }
        public string P8 { get; set; }
        public string P9 { get; set; }
        public string P10 { get; set; }
        public string P11 { get; set; }
        public string P12 { get; set; }
        public string P13 { get; set; }
        public string P14 { get; set; }
        public float P15 { get; set; }
        public float? P16 { get; set; }
        public float? P17 { get; set; }
        public string P18 { get; set; }
        public float? P19 { get; set; }
        public string P20 { get; set; }
        public string P21 { get; set; }
        public string P22 { get; set; }
        public string P23 { get; set; }
        public string P24 { get; set; }
        public string P25 { get; set; }
        public string P26 { get; set; }
        public string P27 { get; set; }
        public string CompanyType { get; set; }
        public DateTime ImportDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ProductFlg { get; set; }
    }

    public class Warehouse
    {
        [SugarColumn(IsPrimaryKey = true)]
        public int Id { get; set; }
        [SugarColumn(ColumnDataType = "date")] // SqlSugar特性
        public DateOnly? Date { get; set; }
        public string P1 { get; set; }
        public string P2 { get; set; }
        public string P3 { get; set; }
        public string P4 { get; set; }
        public string P5 { get; set; }
        public string P6 { get; set; }
        public string P7 { get; set; }
        public string P8 { get; set; }
        public string P9 { get; set; }
        public float P10 { get; set; }
        public float P11 { get; set; }
        public float P12 { get; set; }
        public float P13 { get; set; }
        public float P14 { get; set; }
        public float P15 { get; set; }
        public string P16 { get; set; }
        public string P17 { get; set; }
        public string P18 { get; set; }
        public string P19 { get; set; }
        public string P20 { get; set; }
        public string P21 { get; set; }
        public string P22 { get; set; }
        public string P23 { get; set; }
        public string P24 { get; set; }
        public string P25 { get; set; }
        public string P26 { get; set; }
        public string P27 { get; set; }
        public string P28 { get; set; }
        public string P29 { get; set; }
        public string CompanyType { get; set; }
        public DateTime ImportDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ProductFlg { get; set; }
    }
    public class WarehouseComplete
    {
        [SugarColumn(IsPrimaryKey = true)]
        public int Id { get; set; }
        [SugarColumn(ColumnDataType = "date")] // SqlSugar特性
        public DateOnly? Date { get; set; }
        public string P1 { get; set; }
        public string P2 { get; set; }
        public string P3 { get; set; }
        public string P4 { get; set; }
        public string P5 { get; set; }
        public string P6 { get; set; }
        public string P7 { get; set; }
        public string P8 { get; set; }
        public string P9 { get; set; }
        public float? P10 { get; set; }
        public float? P11 { get; set; }
        public float? P12 { get; set; }
        public float? P13 { get; set; }
        public float? P14 { get; set; }
        public float? P15 { get; set; }
        public string P16 { get; set; }
        public string P17 { get; set; }
        public string P18 { get; set; }
        public string P19 { get; set; }
        public string P20 { get; set; }
        public string P21 { get; set; }
        public string P22 { get; set; }
        public string P23 { get; set; }
        public string P24 { get; set; }
        public string P25 { get; set; }
        public string P26 { get; set; }
        public string P27 { get; set; }
        public string P28 { get; set; }
        public string P29 { get; set; }
        public string CompanyType { get; set; }
        public DateTime ImportDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ProductFlg { get; set; }
    }

    public class DirectoryClass
    {
        [SugarColumn(IsPrimaryKey = true)]
        public int Id { get; set; }
        public string receiptno { get; set; }
        public string material { get; set; }
        public string specs { get; set; }
        public string unit { get; set; }
        public string bigclass { get; set; }
        public string smallclass { get; set; }
    }

    public class ProductMarking
    {
        [SugarColumn(IsPrimaryKey = true)]
        public int Id { get; set; }
        public string BigClass { get; set; }
        public string SubClass { get; set; }
        public string ProductFlg { get; set; }
    }

    public class TicketResultDto
    {
        // 可根据需要添加Ticket表的其他字段
        public string P8 { get; set; } // Ticket表的公司字段
        public string P13 { get; set; } // Ticket表的规格字段
        public string BigClass { get; set; } // DirectoryClass表的大类字段
        public string SubClass { get; set; } // DirectoryClass表的小类字段
        public string IsFinishedProduct { get; set; } // ProductMarking表的是否成品字段
    }

    // 定义入库分页结果模型
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } // 当前页数据
        public int TotalCount { get; set; } // 总记录数
        public int TotalPages { get; set; } // 总页数
        public int CurrentPage { get; set; } // 当前页码
        public int PageSize { get; set; } // 每页条数
    }

    public class Result
    {
        public string Column1 { get; set; }
        public string Column21 { get; set; }
    }
}

namespace InventoryManagement.Models
{
    public class InventorySummary
    {
        // 第一张表数据
        public string Receipt { get; set; } // 单据编号（FirstTableColumn0）
        public string MaterialName { get; set; } // 产品名称（FirstTableColumn1）
        public string Specification { get; set; } // 产品规格型号（FirstTableColumn2）
        public string Unit { get; set; } // 产品计量单位（FirstTableColumn3）
        public string ProductCode { get; set; } // 商品编号（FirstTableColumn4）
        public string NewProduct { get; set; } // 是否新产品（FirstTableColumn5）
        public string Exported { get; set; } // 产品是否出口（FirstTableColumn6）

        // 计算列（第一张表）
        public float TotalStock { get; set; } // 产品产量（CalculatedColumn5）

        // 第二张表数据
        public float UnitPrice { get; set; } // 实际销售的不含税平均单价（SecondTableColumn2）
        public float TicketQuantity { get; set; } // 本月实际销售产品数量（SecondTableColumn3）
        public float TicketAmount { get; set; } // 开票销售金额(不含税)（SecondTableColumn4）
        public float ProductQuantity { get; set; } // 开票销售产品数量（SecondTableColumn5）

        // 计算列（关联后）
        public float StockAmount { get; set; } // 产量金额（单价×总库存）
        public float TicketTotalAmount { get; set; } // 销售产值（单价×单据数量）

        public string ProductFlg { get; set; } // 产品标志（用于区分是否成品）
        public string Source { get; set; }
        public DateOnly? Date { get; set; }
        public string CompanyType { get; set; }
        public int TotalCount { get; set; }
        public int TotalPagesCount { get; set; } // 总页数
        public string P8 { get; set; }
        public string P9 { get; set; }
        public float? P17 { get; set; }
        public float? P15 { get; set; }
        public float P19 { get; set; }
    }

    public class InboundSummary
    {
        public string Receiptno { get; set; }
        public string MaterialName { get; set; } // 产品名称
        public string Specification { get; set; } // 产品规格型号
        public float StockAmount { get; set; } // 金额
        public float TotalInquantity { get; set; } // 数量
        public DateOnly? ImportDate { get; set; }
        public string Companytype { get; set; } // 公司类型
    }
    public class FirstTableItem
    {
        public DateOnly? Date { get; set; } // 或 DateTime?
        public string Column1 { get; set; } // 根据实际类型调整
        public string Column2 { get; set; } // 根据实际类型调整
        public string Column3 { get; set; } // 根据实际类型调整
        public float Column4 { get; set; } // 根据实际类型调整
        public float UnitPrice { get; set; } // 单价
    }
    public class FirstTableItemOut
    {
        public string Date { get; set; } // 或 DateTime?
        public string recepit { get; set; } // 根据实际类型调整
        public string Companytype { get; set; } // 根据实际类型调整
        public string MaterialName { get; set; } // 根据实际类型调整
        public string Specification { get; set; } // 根据实际类型调整
        public string unit { get; set; } // 根据实际类型调整
        public float Quality { get; set; } // 根据实际类型调整
        public float UnitPrice { get; set; } // 单价
    }

    public class ProductFlgItem
    {
        public string Column1 { get; set; } 
        public string Column2 { get; set; } 
        public string Column3 { get; set; }
        public string Column4 { get; set; } 
        public float CalculatedColumn5 { get; set; } 
        public string ProductFlg { get; set; } 
        public string CompanyType { get; set; }
        public string Receipt { get; set; } 
        public float Amount { get; set; }
        public DateOnly? Date { get; set; }
    }

    public class ProductSummary
    {
        public string Column1 { get; set; }
        public string Column2 { get; set; }
        public string Column3 { get; set; }
        public string Column4 { get; set; }
        public float CalculatedColumn5 { get; set; }
        public string ProductFlgValue { get; set; }
    }
}

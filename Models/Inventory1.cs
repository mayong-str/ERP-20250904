using SqlSugar;

namespace InventoryManagement.Models
{
    public class Inventory1
    {
        public string Date { get; set; }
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
    }
}

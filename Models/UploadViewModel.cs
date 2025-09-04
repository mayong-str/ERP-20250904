namespace InventoryManagement.Models
{
    public class UploadViewModel
    {
        public IFormFile File { get; set; } // 将 HttpPostedFileBase 替换为 IFormFile
        public DateTime SelectedMonth { get; set; }
        public string CompanyType { get; set; }
    }
}

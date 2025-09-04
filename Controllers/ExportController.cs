using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using SqlSugar;
using System.Data;
using System.IO;

namespace InventoryManagement.Controllers
{
    public class ExportController : Controller
    {
        private readonly ISqlSugarClient _db;
        public ExportController(ISqlSugarClient db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ExportByDate(DateTime startDate, string companytype)
        {
            var data = _db.Queryable<Inventory>()
                         .Where(t => t.ImportDate >= startDate & t.ImportDate <= startDate.AddDays(30) & t.CompanyType == companytype)
                         .ToList();

            // 将数据转换为 DataTable
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("日期", typeof(string));
            dataTable.Columns.Add("单位名称", typeof(string));
            dataTable.Columns.Add("物料名称", typeof(string));
            dataTable.Columns.Add("物料规格", typeof(string));
            dataTable.Columns.Add("单位", typeof(string));
            dataTable.Columns.Add("业务分类", typeof(string));
            dataTable.Columns.Add("期初数量", typeof(string));
            dataTable.Columns.Add("期初金额", typeof(string));
            dataTable.Columns.Add("成品入库数量", typeof(string));
            dataTable.Columns.Add("成品入库金额", typeof(string));
            dataTable.Columns.Add("成品出库数量", typeof(string));
            dataTable.Columns.Add("成品出库金额", typeof(string));
            dataTable.Columns.Add("研发领料数量", typeof(string));
            dataTable.Columns.Add("研发领料金额", typeof(string));
            dataTable.Columns.Add("期末数量", typeof(string));
            dataTable.Columns.Add("期末金额", typeof(string));
            dataTable.Columns.Add("单据编号", typeof(string));
            dataTable.Columns.Add("商品编号", typeof(string));


            foreach (var item in data)
            {
                dataTable.Rows.Add(item.Date, item.Company, item.Material, item.Specs, item.Unit, item.Classify, item.Quantity, item.Amount, item.Inquantity, item.Inamount, item.Outquantity, item.Outamount, item.Materialquantity, item.Materialamount, item.Lastquantity, item.Lastamount, item.Receiptno, item.Productno);
            }

            DataTableToExcel(dataTable, "D:\\" + companytype + startDate.ToString("yyyy年MM月") + "成品库存明细账"  + ".xlsx", companytype, startDate.ToString("yyyy年MM月"), "成品库存明细账");


            return Ok("导出数据成功！");
        }
        static void DataTableToExcel(DataTable dataTable, string filePath, string Company, string Date, string title)
        {
            try
            {
                // 创建一个新的工作簿
                IWorkbook workbook = new XSSFWorkbook();
                // 创建一个工作表
                ISheet sheet = workbook.CreateSheet("Sheet1");

                // 添加合并行
                IRow mergeRow = sheet.CreateRow(0);
                ICell mergeCell = mergeRow.CreateCell(0);
                mergeCell.SetCellValue(Company + Date + title); 
                sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, dataTable.Columns.Count - 1));

                // 创建表头行
                IRow headerRow = sheet.CreateRow(1);
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    ICell cell = headerRow.CreateCell(i);
                    cell.SetCellValue(dataTable.Columns[i].ColumnName);
                }

                // 填充数据行
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    IRow dataRow = sheet.CreateRow(i + 2);
                    for (int j = 0; j < dataTable.Columns.Count; j++)
                    {
                        ICell cell = dataRow.CreateCell(j);
                        cell.SetCellValue(dataTable.Rows[i][j].ToString());
                    }
                }

                // 调整列宽
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    sheet.AutoSizeColumn(i);
                }

                // 保存文件
                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    workbook.Write(fs);
                }

                Console.WriteLine($"Excel 文件已成功保存到 {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
            }
        }

        public IActionResult ExportByTicket(DateTime startDate, string companytype)
        {
            var data = _db.Queryable<Ticketcomplete>()
                         .Where(t => t.ImportDate == startDate & t.CompanyType == companytype)
                         .ToList();

            // 将数据转换为 DataTable
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("序号", typeof(string));
            dataTable.Columns.Add("发票代码", typeof(string));
            dataTable.Columns.Add("发票号码", typeof(string));
            dataTable.Columns.Add("数电发票号码", typeof(string));
            dataTable.Columns.Add("销方识别号", typeof(string));
            dataTable.Columns.Add("销方名称", typeof(string));
            dataTable.Columns.Add("购买方识别号", typeof(string));
            dataTable.Columns.Add("购买方名称", typeof(string));
            dataTable.Columns.Add("开票日期", typeof(string));
            dataTable.Columns.Add("税收分类编码", typeof(string));
            dataTable.Columns.Add("特定业务类型", typeof(string));
            dataTable.Columns.Add("货物或应税劳务名称", typeof(string));
            dataTable.Columns.Add("规格型号", typeof(string));
            dataTable.Columns.Add("单位", typeof(string));
            dataTable.Columns.Add("数量", typeof(string));
            dataTable.Columns.Add("单价", typeof(string));
            dataTable.Columns.Add("金额", typeof(string));
            dataTable.Columns.Add("税率", typeof(string));
            dataTable.Columns.Add("税额", typeof(string));
            dataTable.Columns.Add("价税合计", typeof(string));
            dataTable.Columns.Add("发票来源", typeof(string));
            dataTable.Columns.Add("发票票种", typeof(string));
            dataTable.Columns.Add("发票状态", typeof(string));
            dataTable.Columns.Add("是否整数发票", typeof(string));
            dataTable.Columns.Add("发票风险等级", typeof(string));
            dataTable.Columns.Add("开票人", typeof(string));
            dataTable.Columns.Add("备注", typeof(string));


            foreach (var item in data)
            {
                dataTable.Rows.Add(item.P1, item.P2, item.P3, item.P4, item.P5, item.P6, item.P7, item.P8, item.P9, item.P10, item.P11, item.P12, item.P13, item.P14, item.P15, item.P16, item.P17, item.P18, item.P19, item.P20, item.P21, item.P22, item.P23, item.P24, item.P25, item.P26, item.P27);
            }

            DataTableToExcel(dataTable, "D:\\" + companytype + startDate.ToString("yyyy年MM月") + "产值取数" + ".xlsx", companytype, startDate.ToString("yyyy年MM月"), "产值取数");


            return Ok("导出数据成功！");
        }
        public IActionResult ExportByWarehouse(DateTime startDate, string companytype)
        {
            var data = _db.Queryable<WarehouseComplete>()
                         .Where(t => t.ImportDate == startDate & t.CompanyType == companytype)
                         .ToList();

            // 将数据转换为 DataTable
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("日期", typeof(string));
            dataTable.Columns.Add("发票号", typeof(string));
            dataTable.Columns.Add("凭证号", typeof(string));
            dataTable.Columns.Add("单位名称", typeof(string));
            dataTable.Columns.Add("物料名称", typeof(string));
            dataTable.Columns.Add("物料规格", typeof(string));
            dataTable.Columns.Add("单位", typeof(string));
            dataTable.Columns.Add("业务分类", typeof(string));
            dataTable.Columns.Add("期初数量", typeof(string));
            dataTable.Columns.Add("期初金额", typeof(string));
            dataTable.Columns.Add("采购入库数量", typeof(string));
            dataTable.Columns.Add("采购入库金额", typeof(string));
            dataTable.Columns.Add("暂估入库数量", typeof(string));
            dataTable.Columns.Add("暂估入库金额", typeof(string));
            dataTable.Columns.Add("其他入库数量", typeof(string));
            dataTable.Columns.Add("其他入库金额", typeof(string));
            dataTable.Columns.Add("销售出库数量", typeof(string));
            dataTable.Columns.Add("销售出库金额", typeof(string));
            dataTable.Columns.Add("工程领料数量", typeof(string));
            dataTable.Columns.Add("工程领料金额", typeof(string));
            dataTable.Columns.Add("研发领料数量", typeof(string));
            dataTable.Columns.Add("研发领料金额", typeof(string));
            dataTable.Columns.Add("办公出库数量", typeof(string));
            dataTable.Columns.Add("办公出库金额", typeof(string));
            dataTable.Columns.Add("其他出库数量", typeof(string));
            dataTable.Columns.Add("其他出库金额", typeof(string));
            dataTable.Columns.Add("期末数量", typeof(string)); 
            dataTable.Columns.Add("期末金额", typeof(string));
            dataTable.Columns.Add("单据编号", typeof(string));
            dataTable.Columns.Add("商品编号", typeof(string));


            foreach (var item in data)
            {
                dataTable.Rows.Add(item.Date, item.P1, item.P2, item.P3, item.P4, item.P5, item.P6, item.P7, item.P8, item.P9, item.P10, item.P11, item.P12, item.P13, item.P14, item.P15, item.P16, item.P17, item.P18, item.P19, item.P20, item.P21, item.P22, item.P23, item.P24, item.P25, item.P26, item.P27, item.P28, item.P29);
            }

            DataTableToExcel(dataTable, "D:\\" + companytype + startDate.ToString("yyyy年MM月") + "仓存" + ".xlsx", companytype, startDate.ToString("yyyy年MM月"), "仓存");


            return Ok("导出数据成功！");
        }
        public IActionResult ExportByDirectoryClass()
        {
            var data = _db.Queryable<DirectoryClass>()
                         .ToList();

            // 将数据转换为 DataTable
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("编号", typeof(string));
            dataTable.Columns.Add("品名", typeof(string));
            dataTable.Columns.Add("型号规格", typeof(string));
            dataTable.Columns.Add("计量单位", typeof(string));
            dataTable.Columns.Add("大类", typeof(string));
            dataTable.Columns.Add("小类", typeof(string));

            foreach (var item in data)
            {
                dataTable.Rows.Add(item.receiptno, item.material, item.specs, item.unit, item.bigclass, item.smallclass);
            }

            DataTableToExcel(dataTable, "D:\\" + "商品目录.xlsx", "", "", "商品目录");


            return Ok("导出数据成功！");
        }
    }
}

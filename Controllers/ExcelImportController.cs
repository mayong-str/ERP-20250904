using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SqlSugar;
using System.Diagnostics;
using System.Globalization;

namespace InventoryManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExcelImportController : ControllerBase
    {
        private readonly ISqlSugarClient _db;

        public ExcelImportController(ISqlSugarClient db)
        {
            _db = db;
        }


        public IActionResult Index([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("未提供文件");
            }

            //if (!Path.GetExtension(file.FileName).Equals(".xls", System.StringComparison.OrdinalIgnoreCase) || !Path.GetExtension(file.FileName).Equals(".xlsx", System.StringComparison.OrdinalIgnoreCase))
            //{
            //    return BadRequest("只支持 .xlsx 文件");
            //}
            

            string fileName = file.FileName.Substring(0, 2);
            var users = new List<Inventory>();

            using (var stream = new MemoryStream())
            {
                file.CopyTo(stream);
                stream.Position = 0;
                IWorkbook workbook = null;
                if (Path.GetExtension(file.FileName).Equals(".xls", System.StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new HSSFWorkbook(stream);
                }
                else if (Path.GetExtension(file.FileName).Equals(".xlsx", System.StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new XSSFWorkbook(stream);// 处理新版Excel
                }
                else
                {
                    return BadRequest("不支持的文件格式");
                }

                ISheet sheet = workbook.GetSheetAt(0);

                for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
                {
                    IRow row = sheet.GetRow(rowIndex);
                    if (row == null)
                    {
                        continue;
                    }

                    DateOnly? date = GetDateOnlyFromCell(row.GetCell(0));
                    string outType = string.Empty;
                    if (row.GetCell(8)?.ToString() =="- 0" && row.GetCell(10)?.ToString() != "- 0")
                    {
                        outType = "成品出库";
                    }
                    else if (row.GetCell(8)?.ToString() != "- 0" && row.GetCell(10)?.ToString() == "- 0")
                    {
                        outType = "成品入库";
                    }
                    else
                    {
                        outType = "";
                    }
                    Inventory inventoryDetail = new Inventory
                    {
                        Date = date,
                        Company = row.GetCell(1)?.ToString() ?? string.Empty,
                        Material = row.GetCell(2)?.ToString() ?? string.Empty,
                        Specs = row.GetCell(3)?.ToString() ?? string.Empty,
                        Unit = row.GetCell(4)?.ToString() ?? string.Empty,
                        Classify = row.GetCell(5)?.ToString() ?? string.Empty,
                        Quantity = row.GetCell(6)?.ToString() ?? string.Empty,
                        Amount = row.GetCell(7)?.ToString() ?? string.Empty,
                        Inquantity = row.GetCell(8)?.ToString() ?? string.Empty,
                        Inamount = row.GetCell(9)?.ToString() ?? string.Empty,
                        Outquantity = row.GetCell(10)?.ToString() ?? string.Empty,
                        Outamount = row.GetCell(11)?.ToString() ?? string.Empty,
                        Materialquantity = row.GetCell(12)?.ToString() ?? string.Empty,
                        Materialamount = row.GetCell(13)?.ToString() ?? string.Empty,
                        Lastquantity = row.GetCell(14)?.ToString() ?? string.Empty,
                        Lastamount = row.GetCell(15)?.ToString() ?? string.Empty,
                        Receiptno = row.GetCell(16)?.ToString() ?? string.Empty,
                        Productno = row.GetCell(17)?.ToString() ?? string.Empty,
                        Lasttime = DateTime.Now,
                        CompanyType = fileName,
                        Type = outType,
                    };
                    users.Add(inventoryDetail);
                }
            }

            try
            {
                _db.Insertable(users).ExecuteCommand();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"数据库操作失败: {ex.Message}");
            }

            return Ok("数据导入成功！");

        }

        [HttpDelete]
        public IActionResult DeleteAll()
        {
            try
            {
                int rows = _db.Deleteable<Inventory>().ExecuteCommand();
                if (rows > 0)
                {
                    return Ok("数据删除成功！");
                }
                else
                {
                    return NotFound("没有数据可以删除！");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("数据删除失败！");
            }
        }

        public static DateOnly? GetDateOnlyFromCell(ICell cell)
        {
            if (cell == null) return null;

            try
            {
                switch (cell.CellType)
                {
                    case CellType.Numeric:
                        if (DateUtil.IsCellDateFormatted(cell))
                        {
                            return DateOnly.FromDateTime((DateTime)cell.DateCellValue);
                        }
                        // 处理Excel数字日期（OLE自动化日期）
                        return DateOnly.FromDateTime(DateTime.FromOADate(cell.NumericCellValue));

                    case CellType.String:
                        if (DateOnly.TryParse(cell.StringCellValue, CultureInfo.InvariantCulture, out var dateOnly))
                        {
                            return dateOnly;
                        }
                        break;
                }
            }
            catch
            {
                // 记录错误或返回null
            }

            return null;
        }
    }
}

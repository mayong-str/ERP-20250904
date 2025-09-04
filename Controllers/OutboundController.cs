using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.HSSF.Record;
using NPOI.SS.Formula.Functions;
using NPOI.SS.Formula.PTG;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using SqlSugar;
using System.Data;
using System.Diagnostics;
using System.Drawing.Printing;
using static Npgsql.Replication.PgOutput.Messages.RelationMessage;

namespace InventoryManagement.Controllers
{
    public class OutboundController : Controller
    {
        private readonly ISqlSugarClient _db;
        public OutboundController(ISqlSugarClient db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ExcelImport()
        {
            var inventory = _db.Queryable<Inventory>().ToList(); //显示全部信息
            return View(inventory);
        }

        [HttpPost]
        public IActionResult GetAllDetails([FromBody] Inventory user)
        {
            List<Inventory> inventory = new List<Inventory>();
            if (user.Receiptno != "")
            {
                inventory = _db.Queryable<Inventory>().Where(s => s.Receiptno == user.Receiptno).ToList();
            }
            else
            {
                inventory = _db.Queryable<Inventory>().Where(s => s.Type == user.Type && s.Date >= DateOnly.FromDateTime(user.StartDate) && s.Date <= DateOnly.FromDateTime(user.EndDate) && s.CompanyType == user.CompanyType).ToList();
            }
            return Ok(inventory);
        }
        [HttpPost]
        public IActionResult GetAllDetails1([FromBody] Inventory user, int pageNumber = 1)
        {
            var query = _db.Queryable<Inventory>();

            // 条件过滤
            if (!string.IsNullOrEmpty(user.Receiptno))
            {
                query = query.Where(s => s.Receiptno == user.Receiptno);
            }
            else
            {
                if (!string.IsNullOrEmpty(user.Type))
                    query = query.Where(s => s.Type == user.Type);

                if (user.StartDate.ToString() != "")
                    query = query.Where(s => s.ImportDate >= user.StartDate);

                if (user.EndDate.ToString() != "")
                    query = query.Where(s => s.ImportDate <= user.EndDate);

                if (!string.IsNullOrEmpty(user.CompanyType))
                    query = query.Where(s => s.CompanyType == user.CompanyType);
            }
            // 计算inquantity总汇总（关键：在分页前计算所有符合条件的记录）
            decimal totalInquantity = query.Sum(s => Convert.ToInt32(s.Outquantity)); // 处理可能的null值
            // 分页设置
            int pageSize = 50;
            int skip = (pageNumber - 1) * pageSize;
            // 分页处理
            var totalCount = query.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            var inventory = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            // 返回分页结果
            return Ok(new
            {
                Data = inventory,
                TotalCount = totalCount,
                TotalPages = totalPages,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                TotalInquantity = totalInquantity // 总汇总值
            });
        }
        public IActionResult GetAllDetails2([FromBody] Warehouse user, int pageNumber = 1)
        {
            #region
            //try
            //{
            //    user = user ?? new Ticket(); // 确保user不为null
            //    var dbQuery = _db.Queryable<Ticket>();
            //    // 商品编号条件
            //    if (!string.IsNullOrEmpty(user.P4))
            //    {
            //        dbQuery = dbQuery.Where(f => f.P4 == user.P4);
            //    }
            //    // 物料名称条件
            //    if (!string.IsNullOrEmpty(user.P13))
            //    {
            //        dbQuery = dbQuery.Where(f => f.P13 == user.P13);
            //    }

            //    // 开始时间条件
            //    if (user.StartDate != null)
            //    {
            //        dbQuery = dbQuery.Where(f => f.ImportDate >= user.StartDate);
            //    }

            //    // 结束时间条件
            //    if (user.EndDate != null)
            //    {
            //        dbQuery = dbQuery.Where(f => f.ImportDate <= user.EndDate);
            //    }

            //    // 所属公司条件
            //    if (!string.IsNullOrEmpty(user.CompanyType))
            //    {
            //        dbQuery = dbQuery.Where(f => f.CompanyType == user.CompanyType);
            //    }

            //    dbQuery = dbQuery.Where(f => f.ProductFlg == "是"); 
            //    // 分页设置
            //    int pageSize = 50;
            //    int skip = (pageNumber - 1) * pageSize;

            //    // 1. 从Ticket表查询数据（先获取总记录数，避免后续ToList()后丢失计数）
            //    int totalRecords = dbQuery.Count();
            //    var totals = dbQuery
            //        .Select(f => new
            //        {
            //            receiptno = f.P4,    // 编号
            //            material = f.P12,    // 名称
            //            specs = f.P13,   // 规格
            //            company = f.P8, // 公司名称
            //            inamount = f.P17, // 金额
            //            inquantity = f.P15, // 数量
            //            companyType = f.CompanyType, // 公司类型
            //            ProductFlg = f.ProductFlg,   // 产品标志
            //            Date = f.P9.Substring(0, 10)
            //        }).ToList();
            //    var firstTableData = dbQuery
            //        .Select(f => new
            //        {
            //            receiptno = f.P4,    // 编号
            //            material = f.P12,    // 名称
            //            specs = f.P13,   // 规格
            //            company = f.P8, // 公司名称
            //            inamount = f.P17, // 金额
            //            inquantity = f.P15, // 数量
            //            companyType = f.CompanyType, // 公司类型
            //            ProductFlg = f.ProductFlg,   // 产品标志
            //            Date = f.P9.Substring(0, 10)
            //        })
            //        .Skip(skip)  // 分页应在这里应用，避免加载全部数据
            //        .Take(pageSize)
            //        .ToList();

            //    float totalTicketQuantity = totals.Sum(s => Convert.ToSingle(s.inquantity));

            //    int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            //    return Ok(new
            //    {
            //        Data = firstTableData,
            //        TotalCount = totalRecords,
            //        TotalPages = totalPages,
            //        CurrentPage = pageNumber,
            //        PageSize = pageSize,
            //        TotalInquantity = totalTicketQuantity
            //    });
            //}
            //catch (Exception ex)
            //{
            //    Debug.WriteLine($"Error: {ex.Message}, StackTrace: {ex.StackTrace}");
            //    return StatusCode(500, "Internal server error：" + ex.Message);
            //}
            #endregion
            try
            {
                var dbQuery = _db.Queryable<Warehouse>();
                var dbQueryTicket = _db.Queryable<Ticket>();

                // 商品编号条件
                if (!string.IsNullOrEmpty(user.P29))
                {
                    dbQuery = dbQuery.Where(f => f.P29 == user.P29);
                    dbQueryTicket = dbQueryTicket.Where(s => s.P13 == user.P29);
                }

                // 开始时间条件
                if (user.StartDate != null)
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate >= user.StartDate);
                    dbQueryTicket = dbQueryTicket.Where(s => s.ImportDate >= user.StartDate);
                }

                // 结束时间条件
                if (user.EndDate != null)
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate <= user.EndDate);
                    dbQueryTicket = dbQueryTicket.Where(s => s.ImportDate <= user.EndDate);
                }

                // 所属公司条件
                if (!string.IsNullOrEmpty(user.CompanyType))
                {
                    dbQuery = dbQuery.Where(f => f.CompanyType == user.CompanyType);
                    dbQueryTicket = dbQueryTicket.Where(s => s.CompanyType == user.CompanyType);
                }

                // 分页设置
                int pageSize = 50;
                int skip = (pageNumber - 1) * pageSize;


                // 1. 从第一张表（Warehouse）查询数据并应用分页
                List<ProductFlgItem> firstTableData = new List<ProductFlgItem>();

                firstTableData = dbQuery
                .Where(s => s.ProductFlg == "是" /*&& s.P14 != 0*/)
                .Select(f => new ProductFlgItem
                {
                    Column1 = f.P4,    // 物料名称
                    Column2 = f.P5,    // 规格（关联字段）
                    Column3 = f.P6,    // 单位
                    Column4 = f.P29,   // 商品编号
                    CalculatedColumn5 = f.P10 + f.P12,  // 采购入库+暂存入库
                    ProductFlg = f.ProductFlg, // 产品标志（用于区分是否成品）
                    CompanyType = f.CompanyType
                })
                .ToList();


                // 2. 提取关联字段（规格）的唯一值
                //var column2Values = firstTableData.Select(f => f.Column2).ToList();
                var column2Values = firstTableData
                // 先组合 Column1 和 Column2 进行去重
                .Select(f => new { f.Column1, f.Column2 })
                .Distinct()
                // 再提取去重后的 Column2
                .Select(item => item.Column2)
                .ToList();

                // 3. 从第二张表（Ticket）查询最新非空数据
                var secondTableData = new List<dynamic>();
                if (column2Values.Any())
                {
                    // 每批处理1000个值（根据数据库性能调整）
                    int batchSize = 1000;
                    int totalBatches = (int)Math.Ceiling(column2Values.Count / (double)batchSize);

                    for (int i = 0; i < totalBatches; i++)
                    {
                        // 提取当前批次的value
                        var batchValues = column2Values.Skip(i * batchSize).Take(batchSize).ToList();

                        // 批次查询
                        var ticketRecords = _db.Queryable<Ticket>()
                            .Where(s => batchValues.Contains(s.P13) && s.P19 != null && s.CompanyType == user.CompanyType && s.ImportDate <= user.StartDate)
                            .Select(s => new
                            {
                                s.P4,
                                s.P12,
                                s.P13,
                                s.P8,
                                s.P15,
                                s.P17,
                                s.P19,
                                s.P9,
                                s.CompanyType,
                                s.ImportDate,
                                s.ProductFlg
                            })
                            .ToList();
                        var p13List = ticketRecords.Select(t => t.P13.ToString()).Distinct().ToList();
                        var queryResult = _db.Queryable<Ticket>()
    .Where(s => p13List.Contains(s.P13) && s.P19 != 0 && s.CompanyType == user.CompanyType)
    .GroupBy(s => new { s.P13, s.P4, s.P12, s.P8, s.P15, s.P17, s.P9, s.ProductFlg, s.CompanyType })
    .Select(s => new
    {
        P4 = s.P4,
        P12 = s.P12,
        P13 = s.P13,
        P8 = s.P8,
        P15 = s.P15,
        P17 = s.P17,
        P9 = s.P9,
        ProductFlg = s.ProductFlg,
        CompanyType = s.CompanyType,
        MaxImportDate = SqlFunc.AggregateMax(s.ImportDate)
    })
    .ToList();

                        // 批次处理
                        var batchLatest = ticketRecords
                            .GroupBy(s => s.P13)
                            .Select(g => g.OrderByDescending(x => x.ImportDate).First())
                            .Select(t => new
                            {
                                Column1 = t.P4, // 商品编号
                                Column2 = t.P12, // 物料名称
                                Column3 = t.P8, // 公司名称
                                Column4 = t.P9.Substring(0, 10),
                                CompanyType = t.CompanyType,
                                Column21 = t.P13,
                                Column22 = t.P19,
                                Column23 = t.P15,
                                Column24 = t.P17,
                                Column25 = t.ProductFlg,
                            })
                            .ToList();

                        secondTableData.AddRange(batchLatest);
                    }
                }
                #region 
                var ticketRecordsIn = _db.Queryable<Ticket>()
                    .Where(s => s.CompanyType == user.CompanyType && s.ImportDate == user.StartDate)
                    .Select(s => new
                    {
                        s.P13,
                        s.P15,
                        s.P17,
                    })
                    .ToList();
                #endregion
                // 1. 将 ticketRecordsIn 转换为字典：Key=P13，Value=P15
                var ticketRecordsInDict = ticketRecordsIn
                    .ToDictionary(item => item.P13, item => item.P15);
                var ticketRecordsAmountDict = ticketRecordsIn
                   .ToDictionary(item => item.P13, item => item.P17);

                // 2. 创建新的集合，更新 Column23 的值
                var updatedSecondTableData = secondTableData
                    .Select(record => new
                    {
                        P4 = record.Column1,
                        P12 = record.Column2,
                        P8 = record.Column3,
                        P9 = record.Column4,
                        CompanyType = record.CompanyType,
                        Column21 = record.Column21,
                        Column22 = record.Column22,
                        // 查找匹配的 P15 值，找不到则保留原有值
                        Column23 = ticketRecordsInDict.TryGetValue(record.Column21, out float newP15)
                            ? newP15
                            : 0,
                        Column24 = ticketRecordsAmountDict.TryGetValue(record.Column21, out float? newP17)
                            ? newP17
                            : 0,
                        Column25 = record.Column25
                        // 其他属性按原样复制
                    })
                    .ToList();
                try
                {
                    // 4. 关联两张表数据，并转换为实体类列表
                    var result = (from first in firstTableData
                                  join second in updatedSecondTableData
                                  on first.Column2 equals second.Column21 into joinedData
                                  from second in joinedData.DefaultIfEmpty() // 左连接的关键
                                  select new InventorySummary
                                  {
                                      Receipt = second?.P4, // 单据编号
                                      P8 = second?.P8, // 公司名称
                                      P9 = second?.P9,
                                      MaterialName = second?.P12, // 产品名称
                                      Specification = second?.Column21, // 产品规格型号
                                      P19 = second?.Column22 ?? 0,// 单价
                                      P15 = second?.Column23 ?? 0, // 数量
                                      P17 = (float?)(second?.Column24 ?? 0.0), //金额
                                      CompanyType = second?.CompanyType,
                                      UnitPrice = second?.Column22 ?? 0, // 实际销售的不含税平均单价
                                  }).ToList();
                    float? totalProductQuantity = 0; // 初始化总开票销售数量

                    //result = result.Where(s => s.TotalStock != 0 || s.ProductQuantity != 0).ToList();
                    //result = result.Where(s => s.TotalStock != 0).ToList();
                    result = result.Where(s => s.UnitPrice != 0).ToList();
                    result = result.Where(s => s.P15 != 0).ToList();
                    totalProductQuantity = result.Sum(s => s.P15);
                    // 获取总记录数以计算总页数
                    int totalRecords = result.Count();
                    int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
                    result = result
                        .Skip(skip)
                        .Take(pageSize)
                        .ToList();
                    // 5. 准备分页模型
                    var paginationModel = new PaginationViewModel<InventorySummary>
                    {

                        Data = result,
                        TotalCount = totalRecords,
                        TotalPages = totalPages,
                        CurrentPage = pageNumber,
                        PageSize = pageSize,
                        TotalInquantity = totalProductQuantity
                    };

                    return Json(paginationModel);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error: {ex.Message}");
                    return StatusCode(500, "Internal server error：" + ex.Message); // 返回 500 状态码
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, "Internal server error：" + ex.Message);
            }
        }
       
        public IActionResult Details(string id)
        {
            string reciptno = id.ToString();
            var detail = _db.Queryable<Inventory>().Where(s => s.Receiptno == reciptno).ToList(); ;
            if (detail == null)
            {
                return NotFound();
            }
            return View(detail);
        }
        public IActionResult Details2(string receiptno, string companytype)
        {
            string reciptno = receiptno.ToString();
            var detail = _db.Queryable<Ticketcomplete>().Where(s => s.P4 == reciptno && s.CompanyType == companytype && s.P15 != 0).ToList();
            if (detail == null)
            {
                return NotFound();
            }
            return View(detail);
        }
        [HttpPost]
        public IActionResult GetAllSummary([FromBody] Inventory user)
        {
            // 从第一张表查询数据，第五列是第六列和第七列的和
            var firstTableData = _db.Queryable<Warehouse>()
                .Select(f => new
                {
                    Column1 = f.P4,
                    Column2 = f.P5,
                    Column3 = f.P6,
                    Column4 = f.P29,
                    CalculatedColumn5 = f.P10 + f.P12
                })
                .ToList();

            // 提取第二列的唯一值作为查询条件
            var column2Values = firstTableData.Select(f => f.Column2).Distinct().ToList();

            // 根据第二列的值从第二张表查询最新且不为空的第三列数据
            var secondTableData = new List<dynamic>();
            foreach (var value in column2Values)
            {
                var latestRecord = _db.Queryable<Ticket>()
                    .Where(s => s.P13 == value && s.P19 != null)
                    .OrderBy(s => s.ImportDate, OrderByType.Desc)
                    .First();

                if (latestRecord != null)
                {
                    secondTableData.Add(new
                    {
                        Column1 = value, // 规格
                        Column2 = latestRecord.P19, //单价
                        Column3 = latestRecord.P15, //数量
                        Column4 = latestRecord.P17, //金额

                    });
                }
            }
            try
            {
                // 关联两张表的数据
                var result = from first in firstTableData
                             join second in secondTableData
                             on first.Column2 equals second.Column1
                             select new
                             {
                                 FirstTableColumn1 = first.Column1, // 物料名称
                                 FirstTableColumn2 = first.Column2, // 规格
                                 FirstTableColumn3 = first.Column3, // 单位
                                 FirstTableColumn4 = first.Column4, // 商品编号

                                 SecondTableColumn2 = second.Column2, //单价
                                 FirstTableCalculatedColumn5 = first.CalculatedColumn5, // 采购入库和暂存入库的和
                                 FirstTableCalculatedColumn6 = second.Column2 * first.CalculatedColumn5, // 金额

                                 SecondTableColumn6 = second.Column2 * second.Column3,
                                 SecondTableColumn5 = second.Column3, //数量
                                 SecondTableColumn3 = second.Column3, //数量
                                 SecondTableColumn4 = second.Column4 //金额
                             };
                return Ok(result);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                return Ok("result");
            }
        }


        // 导出Excel的Action
        [HttpPost]
        public IActionResult ExportToExcel(string P29, DateTime StartDate, DateTime EndDate, string CompanyType, string ProductFlgValue)
        {
            // 1. 获取所有符合条件的数据（不分页）
            var allData = GetAllFilteredData(P29, StartDate, EndDate, CompanyType, ProductFlgValue);
            //var allData = GetSpecificationStatistics(P29, StartDate, EndDate, CompanyType, ProductFlgValue);
            
            // 2. 创建Excel工作簿和工作表
            IWorkbook workbook = new XSSFWorkbook(); // XSSF支持.xlsx格式
            ISheet sheet = workbook.CreateSheet("成品出库明细");

            // 3. 创建表头样式
            ICellStyle headerStyle = workbook.CreateCellStyle();
            IFont headerFont = workbook.CreateFont();
            headerFont.Boldweight = (short)FontBoldWeight.Bold; // 粗体
            headerStyle.SetFont(headerFont);
            headerStyle.FillForegroundColor = IndexedColors.LightCornflowerBlue.Index;
            headerStyle.FillPattern = FillPattern.SolidForeground;
            headerStyle.BorderTop = BorderStyle.Thin;
            headerStyle.BorderBottom = BorderStyle.Thin;
            headerStyle.BorderLeft = BorderStyle.Thin;
            headerStyle.BorderRight = BorderStyle.Thin;

            // 4. 创建数据单元格样式
            ICellStyle dataStyle = workbook.CreateCellStyle();
            dataStyle.BorderTop = BorderStyle.Thin;
            dataStyle.BorderBottom = BorderStyle.Thin;
            dataStyle.BorderLeft = BorderStyle.Thin;
            dataStyle.BorderRight = BorderStyle.Thin;

            // 5. 创建金额数字样式（保留两位小数）
            ICellStyle numberStyle = workbook.CreateCellStyle();
            numberStyle.CloneStyleFrom(dataStyle);
            numberStyle.DataFormat = workbook.CreateDataFormat().GetFormat("0.00");

            // 添加合并行
            IRow mergeRow = sheet.CreateRow(0);
            ICell mergeCell = mergeRow.CreateCell(0);
            mergeCell.SetCellValue(CompanyType);
            ICellStyle cellStyle = sheet.Workbook.CreateCellStyle();
            cellStyle.Alignment = HorizontalAlignment.Center;
            cellStyle.VerticalAlignment = VerticalAlignment.Center;
            mergeCell.CellStyle = cellStyle;
            sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 6));

            IRow secondRow = sheet.CreateRow(1);
            ICell secondCell = secondRow.CreateCell(0);
            secondCell.SetCellValue("成品出库明细");
            ICellStyle cellStyle2 = sheet.Workbook.CreateCellStyle();
            cellStyle2.Alignment = HorizontalAlignment.Center;
            cellStyle2.VerticalAlignment = VerticalAlignment.Center;
            secondCell.CellStyle = cellStyle2;
            sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, 6));

            // 6. 写入表头
            IRow headerRow = sheet.CreateRow(2);
            string[] headers = {
            "日期", "发票号码","单位名称","物料名称", "物料规格", "单位",
            "产成品出库数量"
            };
            for (int i = 0; i < headers.Length; i++)
            {
                ICell cell = headerRow.CreateCell(i);
                cell.SetCellValue(headers[i]);
                cell.CellStyle = headerStyle;
            }

            // 7. 写入数据行
            for (int i = 0; i < allData.Count; i++)
            {
                var item = allData[i];
                IRow dataRow = sheet.CreateRow(i + 3); // 从第4行开始

                // 文本类型单元格
                dataRow.CreateCell(0).SetCellValue(item.Date.ToString() ?? "");
                dataRow.CreateCell(1).SetCellValue(item.recepit ?? "");
                dataRow.CreateCell(2).SetCellValue(item.Companytype ?? "");
                dataRow.CreateCell(3).SetCellValue(item.MaterialName ?? "");
                dataRow.CreateCell(4).SetCellValue(item.Specification ?? "");
                dataRow.CreateCell(5).SetCellValue(item.unit ?? "");
                //dataRow.CreateCell(6).SetCellValue(item.Quality.ToString() ?? "");
                SetNumericCell(dataRow, 6, item.Quality, numberStyle);

                // 设置数据行样式
                for (int j = 0; j < headers.Length; j++)
                {
                    dataRow.Cells[j].CellStyle = j >= 7 && j != 8 ? numberStyle : dataStyle;
                }
            }

            // 8. 自动调整列宽
            for (int i = 0; i < headers.Length; i++)
            {
                sheet.AutoSizeColumn(i);
                // 调整过宽的列
                if (sheet.GetColumnWidth(i) > 5000)
                {
                    sheet.SetColumnWidth(i, 5000);
                }
            }

            // 9. 输出文件
            // 写入内存流
            using (MemoryStream ms = new MemoryStream())
            {
                workbook.Write(ms);
                byte[] fileBytes = ms.ToArray();

                // 指定保存路径（确保目录存在且有写入权限）
                string savePath = @"D:\";
                string fileName = $"{CompanyType}{StartDate.ToString("yyyy年MM月")}成品出库明细表.xlsx";
                string fullPath = Path.Combine(savePath, fileName);

                // 确保目录存在
                Directory.CreateDirectory(savePath);

                // 保存文件到指定路径
                System.IO.File.WriteAllBytes(fullPath, fileBytes);

                // 选项1: 返回文件给客户端下载
                //return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

                // 选项2: 只保存到服务器，返回成功信息
                return Ok("导出数据成功！");
            }
        }
        private void SetNumericCell(IRow row, int cellIndex, float? value, ICellStyle style)
        {
            ICell cell = row.CreateCell(cellIndex);
            if (value.HasValue)
            {
                cell.SetCellValue((double)value.Value);
            }
            else
            {
                cell.SetCellValue(0);
            }
            cell.CellStyle = style;
        }
        private List<FirstTableItemOut> GetAllFilteredData(string P29, DateTime StartDate, DateTime EndDate, string CompanyType, string ProductFlgValue)
        {
            try
            {
                var dbQuery = _db.Queryable<Warehouse>();
                var dbQueryTicket = _db.Queryable<Ticket>();

                // 商品编号条件
                if (!string.IsNullOrEmpty(P29))
                {
                    dbQuery = dbQuery.Where(f => f.P29 == P29);
                    dbQueryTicket = dbQueryTicket.Where(s => s.P13 == P29);
                }

                // 开始时间条件
                if (StartDate != null)
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate >= StartDate);
                    dbQueryTicket = dbQueryTicket.Where(s => s.ImportDate >= StartDate);
                }

                // 结束时间条件
                if (EndDate != null)
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate <= EndDate);
                    dbQueryTicket = dbQueryTicket.Where(s => s.ImportDate <= EndDate);
                }

                // 所属公司条件
                if (!string.IsNullOrEmpty(CompanyType))
                {
                    dbQuery = dbQuery.Where(f => f.CompanyType == CompanyType);
                    dbQueryTicket = dbQueryTicket.Where(s => s.CompanyType == CompanyType);
                }


                // 1. 从第一张表（Warehouse）查询数据并应用分页
                List<ProductFlgItem> firstTableData = new List<ProductFlgItem>();

                firstTableData = dbQuery
                .Where(s => s.ProductFlg == "是" /*&& s.P14 != 0*/)
                .Select(f => new ProductFlgItem
                {
                    Column1 = f.P4,    // 物料名称
                    Column2 = f.P5,    // 规格（关联字段）
                    Column3 = f.P6,    // 单位
                    Column4 = f.P29,   // 商品编号
                    CalculatedColumn5 = f.P10 + f.P12,  // 采购入库+暂存入库
                    ProductFlg = f.ProductFlg, // 产品标志（用于区分是否成品）
                    CompanyType = f.CompanyType
                })
                .ToList();


                // 2. 提取关联字段（规格）的唯一值
                //var column2Values = firstTableData.Select(f => f.Column2).ToList();
                var column2Values = firstTableData
                // 先组合 Column1 和 Column2 进行去重
                .Select(f => new { f.Column1, f.Column2 })
                .Distinct()
                // 再提取去重后的 Column2
                .Select(item => item.Column2)
                .ToList();

                // 3. 从第二张表（Ticket）查询最新非空数据
                var secondTableData = new List<dynamic>();
                if (column2Values.Any())
                {
                    // 每批处理1000个值（根据数据库性能调整）
                    int batchSize = 1000;
                    int totalBatches = (int)Math.Ceiling(column2Values.Count / (double)batchSize);

                    for (int i = 0; i < totalBatches; i++)
                    {
                        // 提取当前批次的value
                        var batchValues = column2Values.Skip(i * batchSize).Take(batchSize).ToList();

                        // 批次查询
                        var ticketRecords = _db.Queryable<Ticket>()
                            .Where(s => batchValues.Contains(s.P13) && s.P19 != null && s.CompanyType == CompanyType && s.ImportDate <= StartDate)
                            .Select(s => new
                            {
                                s.P4,
                                s.P12,
                                s.P13,
                                s.P8,
                                s.P15,
                                s.P17,
                                s.P19,
                                s.P9,
                                s.CompanyType,
                                s.ImportDate,
                                s.ProductFlg,
                                s.P14
                            })
                            .ToList();
                        var p13List = ticketRecords.Select(t => t.P13.ToString()).Distinct().ToList();
                        var queryResult = _db.Queryable<Ticket>()
    .Where(s => p13List.Contains(s.P13) && s.P19 != 0 && s.CompanyType == CompanyType)
    .GroupBy(s => new { s.P13, s.P4, s.P12, s.P8, s.P15, s.P17, s.P9, s.ProductFlg, s.CompanyType, s.P14 })
    .Select(s => new
    {
        P4 = s.P4,
        P12 = s.P12,
        P13 = s.P13,
        P8 = s.P8,
        P15 = s.P15,
        P17 = s.P17,
        P9 = s.P9,
        ProductFlg = s.ProductFlg,
        CompanyType = s.CompanyType,
        P14 = s.P14,
        MaxImportDate = SqlFunc.AggregateMax(s.ImportDate)
    })
    .ToList();

                        // 批次处理
                        var batchLatest = ticketRecords
                            .GroupBy(s => s.P13)
                            .Select(g => g.OrderByDescending(x => x.ImportDate).First())
                            .Select(t => new
                            {
                                Column1 = t.P4, // 商品编号
                                Column2 = t.P12, // 物料名称
                                Column3 = t.P8, // 公司名称
                                Column4 = t.P9.Substring(0, 10),
                                CompanyType = t.CompanyType,
                                Column21 = t.P13,
                                Column22 = t.P19,
                                Column23 = t.P15,
                                Column24 = t.P17,
                                Column25 = t.ProductFlg,
                                Unit = t.P14,
                            })
                            .ToList();

                        secondTableData.AddRange(batchLatest);
                    }
                }
                #region 
                var ticketRecordsIn = _db.Queryable<Ticket>()
                    .Where(s => s.CompanyType == CompanyType && s.ImportDate == StartDate)
                    .Select(s => new
                    {
                        s.P13,
                        s.P15,
                        s.P17,
                    })
                    .ToList();
                #endregion
                // 1. 将 ticketRecordsIn 转换为字典：Key=P13，Value=P15
                var ticketRecordsInDict = ticketRecordsIn
                    .ToDictionary(item => item.P13, item => item.P15);
                var ticketRecordsAmountDict = ticketRecordsIn
                   .ToDictionary(item => item.P13, item => item.P17);

                // 2. 创建新的集合，更新 Column23 的值
                var updatedSecondTableData = secondTableData
                    .Select(record => new
                    {
                        P4 = record.Column1,
                        P12 = record.Column2,
                        P8 = record.Column3,
                        P9 = record.Column4,
                        P13 = record.Column21,
                        P14 = record.Unit,
                        CompanyType = record.CompanyType,
                        Column21 = record.Column21,
                        Column22 = record.Column22,
                        // 查找匹配的 P15 值，找不到则保留原有值
                        Column23 = ticketRecordsInDict.TryGetValue(record.Column21, out float newP15)
                            ? newP15
                            : 0,
                        Column24 = ticketRecordsAmountDict.TryGetValue(record.Column21, out float? newP17)
                            ? newP17
                            : 0,
                        Column25 = record.Column25
                        // 其他属性按原样复制
                    })
                    .ToList();
                try
                {
                    // 4. 关联两张表数据，并转换为实体类列表
                    var result = (from first in firstTableData
                                  join second in updatedSecondTableData
                                  on first.Column2 equals second.Column21 into joinedData
                                  from second in joinedData.DefaultIfEmpty() // 左连接的关键
                                  select new FirstTableItemOut
                                  {
                                      Date = second?.P9.Substring(0, 10),
                                      recepit = second?.P4,
                                      Companytype = second?.P8,
                                      MaterialName = second?.P12,
                                      Specification = second?.P13,
                                      unit = second?.P14,
                                      Quality = second?.Column23 ?? 0,

                                      UnitPrice = second?.Column22 ?? 0, // 实际销售的不含税平均单价
                                  })
                                  .OrderBy(item => item.Date)
                                  .ToList();

                    result = result.Where(s => s.UnitPrice != 0).ToList();
                    result = result.Where(s => s.Quality != 0).ToList();
                    //GetSpecificationStatistics(result);

                    return result;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error: {ex.Message}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
        #region
        public List<FirstTableItemOut> GetSpecificationStatistics(string P29, DateTime StartDate, DateTime EndDate, string CompanyType, string ProductFlgValue)
        {
            try
            {
                var dbQuery = _db.Queryable<Warehouse>();
                var dbQueryTicket = _db.Queryable<Ticket>();

                // 商品编号条件
                if (!string.IsNullOrEmpty(P29))
                {
                    dbQuery = dbQuery.Where(f => f.P29 == P29);
                    dbQueryTicket = dbQueryTicket.Where(s => s.P13 == P29);
                }

                // 开始时间条件
                if (StartDate != null)
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate >= StartDate);
                    dbQueryTicket = dbQueryTicket.Where(s => s.ImportDate >= StartDate);
                }

                // 结束时间条件
                if (EndDate != null)
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate <= EndDate);
                    dbQueryTicket = dbQueryTicket.Where(s => s.ImportDate <= EndDate);
                }

                // 所属公司条件
                if (!string.IsNullOrEmpty(CompanyType))
                {
                    dbQuery = dbQuery.Where(f => f.CompanyType == CompanyType);
                    dbQueryTicket = dbQueryTicket.Where(s => s.CompanyType == CompanyType);
                }


                // 1. 从第一张表（Warehouse）查询数据并应用分页
                List<ProductFlgItem> firstTableData = new List<ProductFlgItem>();

                firstTableData = dbQuery
                .Where(s => s.ProductFlg == "是" /*&& s.P14 != 0*/)
                .Select(f => new ProductFlgItem
                {
                    Column1 = f.P4,    // 物料名称
                    Column2 = f.P5,    // 规格（关联字段）
                    Column3 = f.P6,    // 单位
                    Column4 = f.P29,   // 商品编号
                    CalculatedColumn5 = f.P10 + f.P12,  // 采购入库+暂存入库
                    ProductFlg = f.ProductFlg, // 产品标志（用于区分是否成品）
                    CompanyType = f.CompanyType
                })
                .ToList();


                // 2. 提取关联字段（规格）的唯一值
                //var column2Values = firstTableData.Select(f => f.Column2).ToList();
                var column2Values = firstTableData
                // 先组合 Column1 和 Column2 进行去重
                .Select(f => new { f.Column1, f.Column2 })
                .Distinct()
                // 再提取去重后的 Column2
                .Select(item => item.Column2)
                .ToList();

                // 3. 从第二张表（Ticket）查询最新非空数据
                var secondTableData = new List<dynamic>();
                if (column2Values.Any())
                {
                    // 每批处理1000个值（根据数据库性能调整）
                    int batchSize = 1000;
                    int totalBatches = (int)Math.Ceiling(column2Values.Count / (double)batchSize);

                    for (int i = 0; i < totalBatches; i++)
                    {
                        // 提取当前批次的value
                        var batchValues = column2Values.Skip(i * batchSize).Take(batchSize).ToList();

                        // 批次查询
                        var ticketRecords = _db.Queryable<Ticketcomplete>()
                            .Where(s => batchValues.Contains(s.P13) && s.P19 != null && s.CompanyType == CompanyType && s.ImportDate <= StartDate)
                            .Select(s => new
                            {
                                s.P4,
                                s.P12,
                                s.P13,
                                s.P8,
                                s.P15,
                                s.P17,
                                s.P19,
                                s.P9,
                                s.CompanyType,
                                s.ImportDate,
                                s.ProductFlg,
                                s.P14
                            })
                            .ToList();
                        var p13List = ticketRecords.Select(t => t.P13.ToString()).ToList();
                        var queryResult = _db.Queryable<Ticketcomplete>()
    .Where(s => p13List.Contains(s.P13) && s.P19 != 0 && s.CompanyType == CompanyType)
    .GroupBy(s => new { s.P13, s.P4, s.P12, s.P8, s.P15, s.P17, s.P9, s.ProductFlg, s.CompanyType, s.P14 })
    .Select(s => new
    {
        P4 = s.P4,
        P12 = s.P12,
        P13 = s.P13,
        P8 = s.P8,
        P15 = s.P15,
        P17 = s.P17,
        P9 = s.P9,
        ProductFlg = s.ProductFlg,
        CompanyType = s.CompanyType,
        P14 = s.P14,
        MaxImportDate = SqlFunc.AggregateMax(s.ImportDate)
    })
    .ToList();

                        // 批次处理
                        var batchLatest = ticketRecords
                            .GroupBy(s => new { s.P13, s.P8 })
                            .Select(g => g.OrderByDescending(x => x.ImportDate).First())
                            .Select(t => new
                            {
                                Column1 = t.P4, // 商品编号
                                Column2 = t.P12, // 物料名称
                                Column3 = t.P8, // 公司名称
                                Column4 = t.P9.Substring(0, 10),
                                CompanyType = t.CompanyType,
                                Column21 = t.P13,
                                Column22 = t.P19,
                                Column23 = t.P15,
                                Column24 = t.P17,
                                Column25 = t.ProductFlg,
                                Unit = t.P14,
                            })
                            .ToList();

                        secondTableData.AddRange(batchLatest);
                    }
                }
                try
                {
                    // 4. 关联两张表数据，并转换为实体类列表
                    var result = (from first in firstTableData
                                  join second in secondTableData
                                  on first.Column2 equals second.Column21 into joinedData
                                  from second in joinedData.DefaultIfEmpty() // 左连接的关键
                                  select new FirstTableItemOut
                                  {
                                      Date = second?.Column4,
                                      recepit = second?.Column1,
                                      Companytype = second?.Column3,
                                      MaterialName = second?.Column2,
                                      Specification = second?.Column21,
                                      unit = second?.Unit,
                                      Quality = second?.Column23 ?? 0,

                                      UnitPrice = second?.Column22 ?? 0, // 实际销售的不含税平均单价
                                  })
                                  .OrderBy(item => item.Date)
                                  .ToList();

                    result = result.Where(s => s.UnitPrice != 0).ToList();
                    result = result.Where(s => s.Quality != 0).ToList();

                    return result;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error: {ex.Message}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
        #endregion
    }
}

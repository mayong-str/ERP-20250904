using InventoryManagement.Models;
using MathNet.Numerics.Distributions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using SqlSugar;
using System.Data;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InventoryManagement.Controllers
{
    public class InboundController : Controller
    {
        private readonly ISqlSugarClient _db;
        public InboundController(ISqlSugarClient db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            //// 获取当前日期
            //DateTime today = DateTime.Today;
            //// 设置时间为0时0分9秒
            //DateTime startDate = today.Add(new TimeSpan(0, 0, 0));
            //// 设置时间为23时59分59秒
            //DateTime endDate = today.Add(new TimeSpan(23, 59, 59));
            //var inventory = _db.Queryable<Inventory>().Where(s => s.Lasttime >= startDate && s.Lasttime <= endDate).ToList();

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
            decimal totalInquantity = query.Sum(s => Convert.ToInt32(s.Inquantity));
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
            //    user = user ?? new Warehouse(); // 确保user不为null
            //    var dbQuery = _db.Queryable<Warehouse>();
            //    // 商品编号条件
            //    if (!string.IsNullOrEmpty(user.P28))
            //    {
            //        dbQuery = dbQuery.Where(f => f.P28 == user.P28);
            //    }
            //    // 物料名称条件
            //    if (!string.IsNullOrEmpty(user.P5))
            //    {
            //        dbQuery = dbQuery.Where(f => f.P5 == user.P5);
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
            //    dbQuery = dbQuery.OrderBy(f => f.Date); // 默认排序
            //    // 分页设置
            //    int pageSize = 50;
            //    int skip = (pageNumber - 1) * pageSize;

            //    // 1. 从Ticket表查询数据（先获取总记录数，避免后续ToList()后丢失计数）
            //    int totalRecords = dbQuery.Where(s => s.P14 != 0 && s.ProductFlg == "是").Count();
            //    var totals = dbQuery
            //        .Where(s => s.P14 != 0 && s.ProductFlg == "是")
            //        .Select(f => new
            //        {
            //            MaterialName = f.P4,    // 物料名称  
            //            Specification = f.P5,   // 规格  
            //            Unit = f.P6,            // 单位  
            //            Quantity = f.P14,       // 入库数量  
            //            Receiptno = f.P28,      // 单据编号  
            //            Date = f.Date, // 格式化日期  
            //            Amount = f.P15,         // 金额  
            //            Companytype = f.CompanyType, // 公司类型  
            //            ProductFlg = f.ProductFlg
            //        }).ToList();
            //    var firstTableData = dbQuery
            //        .Where(s => s.P14 != 0 && s.ProductFlg == "是")
            //        .Select(f => new
            //        {
            //            MaterialName = f.P4,    // 物料名称  
            //            Specification = f.P5,   // 规格  
            //            Unit = f.P6,            // 单位  
            //            Quantity = f.P14,       // 入库数量  
            //            Receiptno = f.P28,      // 单据编号  
            //            Date = f.Date, // 格式化日期  
            //            Amount = f.P15,         // 金额  
            //            Companytype = f.CompanyType, // 公司类型  
            //            ProductFlg = f.ProductFlg
            //        })
            //        .Skip(skip)  // 分页应在这里应用，避免加载全部数据
            //        .Take(pageSize)
            //        .ToList();

            //    #region 
            //    // 提取firstTableData中所有不重复的规格
            //    var allSpecifications = totals
            //        .Select(f => f.Specification)
            //        .Distinct()
            //        .ToList();


            //    #endregion

            //    float totalTicketQuantity = totals.Where(t => t.ProductFlg == "是").Sum(s => s.Quantity);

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
            #region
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
                    Receipt = f.P28,
                    CalculatedColumn5 = f.P10 + f.P12,  // 采购入库+暂存入库
                    Amount = f.P15,
                    ProductFlg = f.ProductFlg, // 产品标志（用于区分是否成品）
                    CompanyType = f.CompanyType,
                    Date = f.Date,
                })
                .ToList();


                // 2. 提取关联字段（规格）的唯一值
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
                                s.P13,
                                s.P19,
                                s.P15,
                                s.P17,
                                s.ImportDate,
                                s.ProductFlg
                            })
                            .ToList();

                        // 批次处理
                        var batchLatest = ticketRecords
                            .GroupBy(s => s.P13)
                            .Select(g => g.OrderByDescending(x => x.ImportDate).First())
                            .Select(t => new
                            {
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
                                      Receipt = first.Receipt, // 单据编号
                                      MaterialName = first.Column1, // 产品名称
                                      Specification = first.Column2, // 产品规格型号
                                      TotalStock = first.CalculatedColumn5,// 入库数量
                                      StockAmount = first.Amount, // 入库金额
                                      Date = first.Date,
                                      CompanyType = first.CompanyType, 
                                      UnitPrice = second?.Column22 ?? 0, // 实际销售的不含税平均单价
                                  }).ToList();
                    float totalTicketQuantity = 0; // 初始化总销售数量

                    result = result.Where(s => s.UnitPrice != 0).ToList();
                    result = result.Where(s => s.TotalStock != 0).ToList();
                    totalTicketQuantity = result.Sum(s => s.TotalStock);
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
                        TotalInquantity = totalTicketQuantity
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
            #endregion
        }
        public IActionResult GetAllDetails2_1([FromBody] Warehouse user, int pageNumber = 1)
        {
            Warehouse user2 = user;
            try
            {
                user2 = user2 ?? new Warehouse();
                ISugarQueryable<Warehouse> dbQuery = _db.Queryable<Warehouse>();
                ISugarQueryable<Ticket> dbQueryTicket = _db.Queryable<Ticket>();
                if (!string.IsNullOrEmpty(user2.P29))
                {
                    dbQuery = dbQuery.Where((Warehouse f) => f.P29 == user2.P29);
                    dbQueryTicket = dbQueryTicket.Where((Ticket s) => s.P13 == user2.P29);
                }
                _ = user2.StartDate;
                dbQuery = dbQuery.Where((Warehouse f) => f.ImportDate >= user2.StartDate);
                dbQueryTicket = dbQueryTicket.Where((Ticket s) => s.ImportDate >= user2.StartDate);
                _ = user2.EndDate;
                dbQuery = dbQuery.Where((Warehouse f) => f.ImportDate <= user2.EndDate);
                dbQueryTicket = dbQueryTicket.Where((Ticket s) => s.ImportDate <= user2.EndDate);
                if (!string.IsNullOrEmpty(user2.CompanyType))
                {
                    dbQuery = dbQuery.Where((Warehouse f) => f.CompanyType == user2.CompanyType);
                    dbQueryTicket = dbQueryTicket.Where((Ticket s) => s.CompanyType == user2.CompanyType);
                }
                int pageSize = 50;
                int skip = (pageNumber - 1) * pageSize;
                List<ProductFlgItem> firstTableData = new List<ProductFlgItem>();
                firstTableData = (from s in dbQuery
                                  where s.ProductFlg == "是"
                                  select s into f
                                  select new ProductFlgItem
                                  {
                                      Column1 = f.P4,
                                      Column2 = f.P5,
                                      Column3 = f.P6,
                                      Column4 = f.P29,
                                      Receipt = f.P28,
                                      CalculatedColumn5 = f.P10 + f.P12,
                                      Amount = f.P15,
                                      ProductFlg = f.ProductFlg,
                                      CompanyType = f.CompanyType,
                                      Date = f.Date
                                  }).ToList();
                List<string> column2Values = (from item in firstTableData.Select((ProductFlgItem f) => new { f.Column1, f.Column2 }).Distinct()
                                              select item.Column2).ToList();
                List<object> secondTableData = new List<object>();
                if (column2Values.Any())
                {
                    int batchSize = 1000;
                    int totalBatches = (int)Math.Ceiling((double)column2Values.Count / (double)batchSize);
                    for (int i = 0; i < totalBatches; i++)
                    {
                        List<string> batchValues = column2Values.Skip(i * batchSize).Take(batchSize).ToList();
                        var ticketRecords = (from s in _db.Queryable<Ticket>()
                                             where batchValues.Contains(s.P13) && s.P19 != null && s.CompanyType == user2.CompanyType && s.ImportDate <= user2.StartDate
                                             select new { s.P13, s.P19, s.P15, s.P17, s.ImportDate, s.ProductFlg }).ToList();
                        List<string> p13List = ticketRecords.Select(t => t.P13.ToString()).Distinct().ToList();
                        var queryResult = (from s in _db.Queryable<Ticket>()
                                           where p13List.Contains(s.P13) && s.P19 != (float?)0f && s.CompanyType == user2.CompanyType
                                           group s by s.P13 into s
                                           select new
                                           {
                                               P13 = s.P13,
                                               P19 = SqlFunc.AggregateMax(s.ImportDate)
                                           }).ToList();
                        var batchLatest = (from s in ticketRecords
                                           group s by s.P13 into g
                                           select g.OrderByDescending(x => x.ImportDate).First() into t
                                           select new
                                           {
                                               Column21 = t.P13,
                                               Column22 = t.P19,
                                               Column23 = t.P15,
                                               Column24 = t.P17,
                                               Column25 = t.ProductFlg
                                           }).ToList();
                        secondTableData.AddRange(batchLatest);
                    }
                }
                var ticketRecordsIn = (from s in _db.Queryable<Ticket>()
                                       where s.CompanyType == user2.CompanyType && s.ImportDate == user2.StartDate
                                       select new { s.P13, s.P15, s.P17 }).ToList();
                Dictionary<string, float> ticketRecordsInDict = ticketRecordsIn.ToDictionary(item => item.P13, item => item.P15);
                Dictionary<string, float?> ticketRecordsAmountDict = ticketRecordsIn.ToDictionary(item => item.P13, item => item.P17);
                float num = default(float);
                float? num2 = default(float?);
                var updatedSecondTableData = secondTableData.Select((dynamic record) => new
                {
                    Column21 = (object)record.Column21,
                    Column22 = record.Column22,
                    Column23 = ((ticketRecordsInDict.TryGetValue(record.Column21, out num)) ? num : 0f),
                    Column24 = ((ticketRecordsAmountDict.TryGetValue(record.Column21, out num2)) ? num2 : new float?(0f)),
                    Column25 = (object)record.Column25
                }).ToList();
                try
                {
                    List<InventorySummary> result = (from first in firstTableData
                                                     join second in updatedSecondTableData on (dynamic)first.Column2 equals second.Column21 into joinedData
                                                     from second in joinedData.DefaultIfEmpty()
                                                     select new InventorySummary
                                                     {
                                                         Receipt = first.Receipt,
                                                         MaterialName = first.Column1,
                                                         Specification = first.Column2,
                                                         TotalStock = first.CalculatedColumn5,
                                                         StockAmount = first.Amount,
                                                         Date = first.Date,
                                                         CompanyType = first.CompanyType,
                                                         UnitPrice = second?.Column22 ?? 0,
                                                     }).ToList();
                    float totalTicketQuantity = 0f;
                    result = result.Where((InventorySummary s) => s.UnitPrice != 0f).ToList();
                    result = result.Where((InventorySummary s) => s.TotalStock != 0f).ToList();
                    totalTicketQuantity = result.Sum((InventorySummary s) => s.TotalStock);
                    int totalRecords = result.Count();
                    int totalPages = (int)Math.Ceiling((double)totalRecords / (double)pageSize);
                    result = result.Skip(skip).Take(pageSize).ToList();
                    PaginationViewModel<InventorySummary> paginationModel = new PaginationViewModel<InventorySummary>
                    {
                        Data = result,
                        TotalCount = totalRecords,
                        TotalPages = totalPages,
                        CurrentPage = pageNumber,
                        PageSize = pageSize,
                        TotalInquantity = totalTicketQuantity
                    };
                    return Json(paginationModel);
                }
                catch (Exception ex2)
                {
                    return StatusCode(500, "Internal server error：" + ex2.Message);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error：" + ex.Message);
            }
        }

        //一个按钮对应一个方法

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
        public IActionResult Details2(string date, string companytype)
        {
            // Convert the string 'date' to DateOnly?  
            DateOnly? parsedDate = string.IsNullOrEmpty(date) ? null : DateOnly.Parse(date);

            // Adjust the query to use the parsed values  
            var detail = _db.Queryable<WarehouseComplete>().Where(s => s.Date == parsedDate && s.CompanyType == companytype && s.ProductFlg == "是")
                .ToList();
            foreach (var item in detail)
            {
                // 确保日期格式正确
                item.P14 = (item.P10 + item.P12);
            }
            detail = detail.Where(s => s.P14 != 0).ToList();
            if (detail.Count == 0)
            {
                return NotFound("未查询到数据");
            }
            return View(detail);
        }
        // 导出Excel的Action
        [HttpPost]
        public IActionResult ExportToExcel(string P29, DateTime StartDate, DateTime EndDate, string CompanyType, string ProductFlgValue)
        {
            // 1. 获取所有符合条件的数据（不分页）
            var allData = GetAllFilteredData(P29, StartDate, EndDate, CompanyType, ProductFlgValue);

            // 2. 创建Excel工作簿和工作表
            IWorkbook workbook = new XSSFWorkbook(); // XSSF支持.xlsx格式
            ISheet sheet = workbook.CreateSheet("成品入库明细");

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
            sheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 4));

            IRow secondRow = sheet.CreateRow(1);
            ICell secondCell = secondRow.CreateCell(0);
            secondCell.SetCellValue("成品入库明细");
            ICellStyle cellStyle2 = sheet.Workbook.CreateCellStyle();
            cellStyle2.Alignment = HorizontalAlignment.Center;
            cellStyle2.VerticalAlignment = VerticalAlignment.Center;
            secondCell.CellStyle = cellStyle2;
            sheet.AddMergedRegion(new CellRangeAddress(1, 1, 0, 4));

            // 6. 写入表头
            IRow headerRow = sheet.CreateRow(2);
            string[] headers = {
            "日期", "物料名称", "物料规格", "单位",
            "产成品入库数量"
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
                dataRow.CreateCell(1).SetCellValue(item.Column1 ?? "");
                dataRow.CreateCell(2).SetCellValue(item.Column2 ?? "");
                dataRow.CreateCell(3).SetCellValue(item.Column3 ?? "");
                SetNumericCell(dataRow, 4, item.Column4, numberStyle);

                // 设置数据行样式
                for (int j = 0; j < headers.Length; j++)
                {
                    dataRow.Cells[j].CellStyle = j >= 5 && j != 8 ? numberStyle : dataStyle;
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
                string fileName = $"{CompanyType}{StartDate.ToString("yyyy年MM月")}成品入库明细表.xlsx";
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
        private List<FirstTableItem> GetAllFilteredData(string P29, DateTime StartDate, DateTime EndDate, string CompanyType, string ProductFlgValue)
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
                    Receipt = f.P28,
                    CalculatedColumn5 = f.P10 + f.P12,  // 采购入库+暂存入库  
                    Amount = f.P15,
                    ProductFlg = f.ProductFlg, // 产品标志（用于区分是否成品）  
                    CompanyType = f.CompanyType,
                    Date = f.Date,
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
                                s.P13,
                                s.P19,
                                s.P15,
                                s.P17,
                                s.ImportDate,
                                s.ProductFlg
                            })
                            .ToList();
                        var p13List = ticketRecords.Select(t => t.P13.ToString()).Distinct().ToList();
                        var queryResult = _db.Queryable<Ticket>()
                            .Where(s => p13List.Contains(s.P13) && s.P19 != 0 && s.CompanyType == CompanyType)
                            .GroupBy(s => s.P13)
                            .Select(s => new
                            {
                                P13 = s.P13,
                                P19 = SqlFunc.AggregateMax(s.ImportDate)
                            })
                            .ToList();

                        // 批次处理  
                        var batchLatest = ticketRecords
                            .GroupBy(s => s.P13)
                            .Select(g => g.OrderByDescending(x => x.ImportDate).First())
                            .Select(t => new
                            {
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
                                  select new FirstTableItem
                                  {
                                      Date = first.Date,
                                      Column1 = first.Column1,
                                      Column2 = first.Column2,
                                      Column3 = first.Column3,
                                      Column4 = first.CalculatedColumn5,
                                      UnitPrice = second?.Column22 ?? 0,
                                  })
                                  .OrderBy(item => item.Date)
                                  .ToList();
                    result = result.Where(s => s.UnitPrice != 0).ToList();
                    result = result.Where(s => s.Column4 != 0).ToList();
                    return result;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error: {ex.Message}");
                    return null; // 返回 500 状态码  
                }
            }
            catch
            {
                return null; // 返回 500 状态码
            }

        }
    }
}

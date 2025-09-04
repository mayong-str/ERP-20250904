using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SixLabors.ImageSharp.Metadata.Profiles.Iptc;
using SqlSugar;
using System.Data;
using System.Diagnostics;
using System.Xml;

namespace InventoryManagement.Controllers
{
    public class InventoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        private readonly ISqlSugarClient _db;

        // 构造函数注入SqlSugar客户端
        public InventoryController(ISqlSugarClient db)
        {
            _db = db;
        }

        // 首页方法，返回视图并传递数据
        [HttpPost]
        public IActionResult IndexSummary([FromBody] Warehouse user)
        {
            try
            {
                var dbQuery = _db.Queryable<Warehouse>();

                // 商品编号条件
                if (!string.IsNullOrEmpty(user.P29))
                {
                    dbQuery = dbQuery.Where(f => f.P29 == user.P29);
                }

                // 开始时间条件
                if (user.StartDate.ToString() != "")
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate >= user.StartDate);
                }

                // 结束时间条件
                if (user.EndDate.ToString() != "")
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate <= user.EndDate);
                }

                // 所属公司条件
                if (!string.IsNullOrEmpty(user.CompanyType))
                {
                    dbQuery = dbQuery.Where(f => f.CompanyType == user.CompanyType);
                }
                // 1. 从第一张表（Warehouse）查询数据
                var firstTableData = dbQuery
                    .Select(f => new
                    {
                        Column1 = f.P4,    // 物料名称
                        Column2 = f.P5,    // 规格（关联字段）
                        Column3 = f.P6,    // 单位
                        Column4 = f.P29,   // 商品编号
                        CalculatedColumn5 = f.P10 + f.P12  // 采购入库+暂存入库
                    })
                    .ToList();

                // 2. 提取关联字段（规格）的唯一值
                var column2Values = firstTableData.Select(f => f.Column2).Distinct().ToList();

                // 3. 从第二张表（Ticket）查询最新非空数据
                var secondTableData = new List<dynamic>();
                foreach (var value in column2Values)
                {
                    var latestRecord = _db.Queryable<Ticket>()
                        .Where(s => s.P13 == value && s.P19 != null)  // P13是第二张表的关联字段（规格）
                        .OrderBy(s => s.ImportDate, OrderByType.Desc)  // 按导入日期倒序，取最新
                        .First();

                    if (latestRecord != null)
                    {
                        secondTableData.Add(new
                        {
                            Column21 = value,          // 规格（关联字段）
                            Column22 = latestRecord.P19, // 单价
                            Column23 = latestRecord.P15, // 数量
                            Column24 = latestRecord.P17  // 金额
                        });
                    }
                }

                // 4. 关联两张表数据，并转换为实体类列表
                var result = (from first in firstTableData
                              join second in secondTableData
                              on first.Column2 equals second.Column21
                              select new InventorySummary
                              {
                                  MaterialName = first.Column1, // 产品名称
                                  Specification = first.Column2, // 产品规格型号
                                  Unit = first.Column3, // 产品计量单位
                                  ProductCode = first.Column4, // 商品编号
                                  NewProduct = "", // 是否新产品
                                  UnitPrice = second.Column22, // 实际销售的不含税平均单价
                                  TotalStock = first.CalculatedColumn5,// 产品产量
                                  StockAmount = second.Column22 * first.CalculatedColumn5, // 产量金额（实际销售的不含税平均单价×产品产量）
                                  Exported = "", // 产品是否出口
                                  TicketTotalAmount = second.Column22 * second.Column23, // 销售产值（实际销售的不含税平均单价×本月实际销售产品数量）
                                  TicketQuantity = second.Column23, // 本月实际销售产品数量
                                  ProductQuantity = second.Column23, // 开票销售产品数量
                                  TicketAmount = second.Column24, // 开票销售金额(不含税)

                              }).ToList();


                // 5. 将结果传递到视图
                if (result == null || !result.Any())
                {
                    return Ok(); // 返回 200 状态码，响应体为空
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, "Internal server error：" + ex.Message); // 返回 500 状态码
            }
        }

        // 首页方法，返回视图并传递数据
        [HttpPost]
        public IActionResult IndexSummary1([FromBody] Warehouse user)
        {
            try
            {
                var dbQuery = _db.Queryable<Warehouse>();

                // 商品编号条件
                if (!string.IsNullOrEmpty(user.P29))
                {
                    dbQuery = dbQuery.Where(f => f.P29 == user.P29);
                }

                // 开始时间条件
                if (user.StartDate.ToString() != "")
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate >= user.StartDate);
                }

                // 结束时间条件
                if (user.EndDate.ToString() != "")
                {
                    dbQuery = dbQuery.Where(f => f.ImportDate <= user.EndDate);
                }

                // 所属公司条件
                if (!string.IsNullOrEmpty(user.CompanyType))
                {
                    dbQuery = dbQuery.Where(f => f.CompanyType == user.CompanyType);
                }
                // 1. 从第一张表（Warehouse）查询数据
                var firstTableData = dbQuery
                    .Select(f => new
                    {
                        Column1 = f.P4,    // 物料名称
                        Column2 = f.P5,    // 规格（关联字段）
                        Column3 = f.P6,    // 单位
                        Column4 = f.P29,   // 商品编号
                        CalculatedColumn5 = f.P10 + f.P12  // 采购入库+暂存入库
                    })
                    .ToList();

                // 新增：按规格分组计算TotalStock的汇总值
                var column2TotalStocks = firstTableData
                    .GroupBy(f => f.Column2)
                    .Select(g => new
                    {
                        Column2 = g.Key,
                        TotalStockSum = g.Sum(f => f.CalculatedColumn5)
                    })
                    .ToList();

                // 2. 提取关联字段（规格）的唯一值
                var column2Values = firstTableData.Select(f => f.Column2).Distinct().ToList();

                // 3. 从第二张表（Ticket）查询最新非空数据
                var secondTableData = new List<dynamic>();
                foreach (var value in column2Values)
                {
                    var latestRecord = _db.Queryable<Ticket>()
                        .Where(s => s.P13 == value && s.P19 != null)  // P13是第二张表的关联字段（规格）
                        .OrderBy(s => s.ImportDate, OrderByType.Desc)  // 按导入日期倒序，取最新
                        .First();

                    if (latestRecord != null)
                    {
                        secondTableData.Add(new
                        {
                            Column21 = value,          // 规格（关联字段）
                            Column22 = latestRecord.P19, // 单价
                            Column23 = latestRecord.P15, // 数量
                            Column24 = latestRecord.P17  // 金额
                        });
                    }
                }

                // 4. 关联两张表数据，并转换为实体类列表
                var result = (from first in firstTableData
                              join second in secondTableData on first.Column2 equals second.Column21
                              join totalStock in column2TotalStocks on first.Column2 equals totalStock.Column2
                              select new InventorySummary
                              {
                                  MaterialName = first.Column1, // 产品名称
                                  Specification = first.Column2, // 产品规格型号
                                  Unit = first.Column3, // 产品计量单位
                                  ProductCode = first.Column4, // 商品编号
                                  NewProduct = "", // 是否新产品
                                  UnitPrice = second.Column22, // 实际销售的不含税平均单价
                                  TotalStock = totalStock.TotalStockSum, // 修改为相同规格的CalculatedColumn5汇总值
                                  StockAmount = second.Column22 * totalStock.TotalStockSum, // 产量金额（使用汇总值计算）
                                  Exported = "", // 产品是否出口
                                  TicketTotalAmount = second.Column22 * second.Column23, // 销售产值
                                  TicketQuantity = second.Column23, // 本月实际销售产品数量
                                  ProductQuantity = second.Column23, // 开票销售产品数量
                                  TicketAmount = second.Column24, // 开票销售金额(不含税)
                              }).ToList();


                // 5. 将结果传递到视图
                if (result == null || !result.Any())
                {
                    return Ok(); // 返回 200 状态码，响应体为空
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, "Internal server error：" + ex.Message); // 返回 500 状态码
            }
        }

        public IActionResult IndexSummary2(string productFlgValue, int pageNumber = 1, [FromBody] Warehouse user = null)
        {
            try
            {
                user = user ?? new Warehouse(); // 确保user不为null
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
                int pageSize = 20;
                int skip = (pageNumber - 1) * pageSize;


                // 1. 从第一张表（Warehouse）查询数据并应用分页
                List<ProductFlgItem> firstTableData = new List<ProductFlgItem>();
                if (productFlgValue == "" || productFlgValue == null)
                {
                    firstTableData = dbQuery
                    .Where(s => (s.ProductFlg == "是" || s.ProductFlg=="否")/* && s.P14 != 0*/)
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
                }
                else
                {
                    firstTableData = dbQuery
                    .Where(s => s.ProductFlg == productFlgValue /*&& s.P14 != 0*/)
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
                }
                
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
                            .Where(s => p13List.Contains(s.P13) && s.P19 != 0 && s.CompanyType == user.CompanyType)
                            .GroupBy(s => s.P13)
                            .Select(s => new {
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
                                      MaterialName = first.Column1, // 产品名称
                                      Specification = first.Column2, // 产品规格型号
                                      Unit = first.Column3, // 产品计量单位
                                      ProductCode = first.Column4, // 商品编号
                                      NewProduct = "", // 是否新产品
                                      UnitPrice = second?.Column22 ?? 0, // 实际销售的不含税平均单价，使用空合并运算符处理null
                                      TotalStock = first.CalculatedColumn5,// 产品产量
                                      StockAmount = (second?.Column22 ?? 0) * first.CalculatedColumn5, // 产量金额
                                      Exported = "", // 产品是否出口
                                      TicketTotalAmount = (second?.Column22 ?? 0) * (second?.Column23 ?? 0), // 销售产值
                                      TicketQuantity = second?.Column23 ?? 0, // 本月实际销售产品数量
                                      ProductQuantity = second?.Column23 ?? 0, // 开票销售产品数量
                                      TicketAmount = second?.Column24 ?? 0, // 开票销售金额(不含税)
                                      ProductFlg = first?.ProductFlg ?? "" // 产品标志（用于区分是否成品）
                                  }).ToList();
                    float totalTicketQuantity = 0; // 初始化总销售数量
                    float totalProductQuantity = 0; // 初始化总开票销售数量
                    if (productFlgValue == "" || productFlgValue == null)
                    {
                        totalTicketQuantity = result.Where(d => (d.ProductFlg == "是" || d.ProductFlg =="否") && d.UnitPrice !=0).Sum(s => s.TotalStock);
                        totalProductQuantity = result.Where(s=> s.ProductFlg == "是" || s.ProductFlg == "否").Sum(s=>s.ProductQuantity);
                    }
                    else
                    {
                        totalTicketQuantity = result.Where(d => d.ProductFlg == productFlgValue && d.UnitPrice != 0).Sum(s => s.TotalStock);
                        totalProductQuantity = result.Where(s => s.ProductFlg == productFlgValue).Sum(s => s.ProductQuantity);
                    }
                   
                    result = result.Where(s => s.UnitPrice != 0).ToList();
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
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalItems = totalRecords,
                        TotalPages = totalPages,
                        FilterModel = user, // 传递筛选条件用于分页链接
                        TotalTicketQuantity = totalTicketQuantity, // 总汇总值
                        TotalProductQuantity = totalProductQuantity // 总开票销售数量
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

        // 导出Excel的Action
        [HttpPost]
        public IActionResult ExportToExcel(string P29, DateTime StartDate, DateTime EndDate, string CompanyType, string ProductFlgValue)
        {
            // 1. 获取所有符合条件的数据（不分页）
            var allData = GetAllFilteredData(P29, StartDate, EndDate, CompanyType, ProductFlgValue);

            // 2. 创建Excel工作簿和工作表
            IWorkbook workbook = new XSSFWorkbook(); // XSSF支持.xlsx格式
            ISheet sheet = workbook.CreateSheet("库存汇总数据");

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

            // 6. 写入表头
            IRow headerRow = sheet.CreateRow(0);
            string[] headers = {
            "产品名称", "产品规格型号", "产品计量单位", "商品编号",
            "是否新产品", "不含税平均单价", "产品产量", "产量金额",
            "是否出口", "销售产值", "本月实际销售数量", "开票销售数量", "开票销售金额(不含税)","是否成品"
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
                IRow dataRow = sheet.CreateRow(i + 1); // 从第2行开始

                // 文本类型单元格
                dataRow.CreateCell(0).SetCellValue(item.MaterialName ?? "");
                dataRow.CreateCell(1).SetCellValue(item.Specification ?? "");
                dataRow.CreateCell(2).SetCellValue(item.Unit ?? "");
                dataRow.CreateCell(3).SetCellValue(item.ProductCode ?? "");
                dataRow.CreateCell(4).SetCellValue(item.NewProduct ?? "");
                dataRow.CreateCell(8).SetCellValue(item.Exported ?? "");
                dataRow.CreateCell(13).SetCellValue(item.ProductFlg ?? ""); // 是否成品

                // 数字类型单元格（使用数字样式）
                SetNumericCell(dataRow, 5, item.UnitPrice, numberStyle);
                SetNumericCell(dataRow, 6, item.TotalStock, numberStyle);
                SetNumericCell(dataRow, 7, item.StockAmount, numberStyle);
                SetNumericCell(dataRow, 9, item.TicketTotalAmount, numberStyle);
                SetNumericCell(dataRow, 10, item.TicketQuantity, numberStyle);
                SetNumericCell(dataRow, 11, item.ProductQuantity, numberStyle);
                SetNumericCell(dataRow, 12, item.TicketAmount, numberStyle);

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
                string fileName = $"{CompanyType}{StartDate.ToString("yyyy年MM月")}库存汇总.xlsx";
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

        // 辅助方法：处理数字单元格（处理null值）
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

        // 实际业务方法：获取所有符合条件的数据（请根据实际业务逻辑实现）
        private List<InventorySummary> GetAllFilteredData(string P29, DateTime StartDate, DateTime EndDate, string CompanyType, string ProductFlgValue)
        {
            var dbQuery = _db.Queryable<Warehouse>();

            // 商品编号条件
            if (!string.IsNullOrEmpty(P29))
            {
                dbQuery = dbQuery.Where(f => f.P29 == P29);
            }

            // 开始时间条件
            if (StartDate != null)
            {
                dbQuery = dbQuery.Where(f => f.ImportDate >= StartDate);
            }

            // 结束时间条件
            if (EndDate != null)
            {
                dbQuery = dbQuery.Where(f => f.ImportDate <= EndDate);
            }

            // 所属公司条件
            if (!string.IsNullOrEmpty(CompanyType))
            {
                dbQuery = dbQuery.Where(f => f.CompanyType == CompanyType);
            }
            dbQuery = dbQuery.OrderBy(f => f.Date); // 默认排序

            // 1. 从第一张表（Warehouse）查询数据并应用分页
            List<ProductSummary> firstTableData;
            if (ProductFlgValue == "" || ProductFlgValue == null)
            {
                firstTableData = dbQuery.OrderBy(it => it.Date) // 默认为升序
                .Where(s => /*s.P14 != 0 &&*/ s.ProductFlg == "是" || s.ProductFlg=="否")
                .Select(f => new ProductSummary
                {
                    Column1 = f.P4,    // 物料名称
                    Column2 = f.P5,    // 规格（关联字段）
                    Column3 = f.P6,    // 单位
                    Column4 = f.P29,   // 商品编号
                    CalculatedColumn5 = f.P10 + f.P12,  // 采购入库+暂存入库
                    ProductFlgValue = f.ProductFlg, // 产品标志（用于区分是否成品）
                })
                .ToList();
            }
            else
            {
                firstTableData = dbQuery
                .Where(s => /*s.P14 != 0 &&*/ s.ProductFlg == ProductFlgValue)
                .Select(f => new ProductSummary
                {
                    Column1 = f.P4,    // 物料名称
                    Column2 = f.P5,    // 规格（关联字段）
                    Column3 = f.P6,    // 单位
                    Column4 = f.P29,   // 商品编号
                    CalculatedColumn5 = f.P10 + f.P12,  // 采购入库+暂存入库
                    ProductFlgValue = f.ProductFlg, // 产品标志（用于区分是否成品）
                })
                .ToList();
            }

            // 2. 提取关联字段（规格）的唯一值
            //var column2Values = firstTableData.Select(f => f.Column2).Distinct().ToList();
            var column2Values = firstTableData
            // 先组合 Column1 和 Column2 进行去重
            .Select(f => new { f.Column1, f.Column2 })
            .Distinct()
            // 再提取去重后的 Column2
            .Select(item => item.Column2)
            .ToList();

            // 3. 从第二张表（Ticket）查询最新非空数据
            var secondTableData = new List<dynamic>();
            if (column2Values.Count != 0)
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
                        .Select(s => new {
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
                              select new InventorySummary
                              {
                                  MaterialName = first.Column1, // 产品名称
                                  Specification = first.Column2, // 产品规格型号
                                  Unit = first.Column3, // 产品计量单位
                                  ProductCode = first.Column4, // 商品编号
                                  NewProduct = "", // 是否新产品
                                  UnitPrice = second?.Column22 ?? 0, // 实际销售的不含税平均单价，使用空合并运算符处理null
                                  TotalStock = first.CalculatedColumn5,// 产品产量
                                  StockAmount = (second?.Column22 ?? 0) * first.CalculatedColumn5, // 产量金额
                                  Exported = "", // 产品是否出口
                                  TicketTotalAmount = (second?.Column22 ?? 0) * (second?.Column23 ?? 0), // 销售产值
                                  TicketQuantity = second?.Column23 ?? 0, // 本月实际销售产品数量
                                  ProductQuantity = second?.Column23 ?? 0, // 开票销售产品数量
                                  TicketAmount = second?.Column24 ?? 0, // 开票销售金额(不含税)
                                  ProductFlg = first?.ProductFlgValue ?? "" // 产品标志（用于区分是否成品）
                              }).ToList();
                //result = result.Where(s => s.TotalStock != 0 || s.ProductQuantity != 0).ToList();
                //result = result.Where(s => s.TotalStock != 0).ToList();
                result = result.Where(s => s.UnitPrice != 0).ToList();
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
                throw new Exception("获取数据时发生错误：" + ex.Message);
            }
        }

        /// <summary>
        /// 根据商品编号查询库存明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Details(string code)
        {
            string reciptno = code.ToString();
            var detail = _db.Queryable<WarehouseComplete>()
                .Where(s => s.P29 == reciptno)
                .Take(1)  // 只查询符合条件的第一条记录
                .ToList()
                .FirstOrDefault();  // 获取列表中的第一条数据（如果有）
            if (detail == null)
            {
                return NotFound();
            }
            string specValue = detail.P5;
            DateTime dateTime = detail.ImportDate;
            // 查询表中所有规格等于 specValue 的记录
            var list = _db.Queryable<Ticketcomplete>()
                          .Where(t => t.P13 == specValue && t.ImportDate == dateTime)
                           .Select(t => new {
                               t.P13,
                               t.P15,
                               t.P16,
                               t.P17
                           })
                          .ToList();
            return View(list);
        }
    }
}

using InventoryManagement.Models;
using MathNet.Numerics.Distributions;
using Microsoft.AspNetCore.Mvc;
using NPOI.HPSF;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SqlSugar;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace InventoryManagement.Controllers
{
    public class ImportExcelController : Controller
    {
        private readonly ISqlSugarClient _db;

        public ImportExcelController(ISqlSugarClient db)
        {
            _db = db;
        }

        [HttpPost]
        public IActionResult Index(UploadViewModel upload)
        {
            if (upload.File == null || upload.File.Length == 0)
            {
                return BadRequest("未提供文件");
            }
            if (!Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("只支持 .xls 和 .xlsx 文件");
            }

            var users = new List<Inventory>();

            using (var stream = new MemoryStream())
            {
                upload.File.CopyTo(stream);
                stream.Position = 0;
                IWorkbook workbook = null;
                if (Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new HSSFWorkbook(stream);
                }
                else if (Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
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
                    string str1 = row.GetCell(9)?.ToString();
                    string str2 = row.GetCell(11)?.ToString();
                    if ((row.GetCell(9)?.ToString() == "- 0" && row.GetCell(11)?.ToString() != "- 0") || (row.GetCell(9)?.ToString() == "0" && row.GetCell(11)?.ToString() != "0") || (row.GetCell(9)?.ToString() == "0.00" && row.GetCell(11)?.ToString() != "0.00"))
                    {
                        outType = "成品出库";
                    }
                    else if ((row.GetCell(9)?.ToString() != "- 0" && row.GetCell(11)?.ToString() == "- 0") || (row.GetCell(9)?.ToString() != "0" && row.GetCell(11)?.ToString() == "0") || (row.GetCell(9)?.ToString() != "0.00" && row.GetCell(11)?.ToString() == "0.00"))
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
                        CompanyType = upload.CompanyType,
                        Type = outType,
                        ImportDate = upload.SelectedMonth,
                    };
                    users.Add(inventoryDetail);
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
        }

        [HttpPost]
        #region
        //public async Task<IActionResult> TicketIndex(UploadViewModel upload)
        //{
        //    if (upload.File == null || upload.File.Length == 0)
        //    {
        //        return BadRequest("未提供文件");
        //    }
        //    if (!Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        //    {
        //        return BadRequest("只支持 .xls 和 .xlsx 文件");
        //    }

        //    var users = new List<Ticket>();

        //    using (var stream = new MemoryStream())
        //    {
        //        upload.File.CopyTo(stream);
        //        stream.Position = 0;
        //        IWorkbook workbook = null;
        //        if (Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
        //        {
        //            workbook = new HSSFWorkbook(stream);
        //        }
        //        else if (Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        //        {
        //            workbook = new XSSFWorkbook(stream);// 处理新版Excel
        //        }
        //        else
        //        {
        //            return BadRequest("不支持的文件格式");
        //        }

        //        ISheet sheet = workbook.GetSheetAt(0);

        //        for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
        //        {
        //            IRow row = sheet.GetRow(rowIndex);
        //            if (row == null)
        //            {
        //                continue;
        //            }
        //            string specification = row.GetCell(12)?.ToString() ?? string.Empty; // 规格

        //            specification = specification.TrimEnd(); // 移除末尾空格

        //            // 检查末尾是否有“-DY”并移除
        //            if (specification.EndsWith("-DY", StringComparison.OrdinalIgnoreCase))
        //            {
        //                specification = specification.Substring(0, specification.Length - 3);
        //                // 移除可能残留的空格
        //                specification = specification.TrimEnd();
        //            }
        //            // 检查末尾是否有“(guide)”并移除
        //            if (specification.EndsWith("(guide)", StringComparison.OrdinalIgnoreCase))
        //            {
        //                specification = specification.Substring(0, specification.Length - 7);
        //                // 移除可能残留的空格
        //                specification = specification.TrimEnd();
        //            }

        //            string p15 = row.GetCell(14)?.ToString() ?? string.Empty;
        //            if (string.IsNullOrEmpty(p15))
        //            {
        //                p15 = "0"; // 如果为空，设置为0
        //            }
        //            float? p16 = row.GetCell(15)?.ToString() == "" ? (float?)null : float.Parse(row.GetCell(15)?.ToString());

        //            float? p17 = row.GetCell(16)?.ToString() == "" ? (float?)null : float.Parse(row.GetCell(16)?.ToString());
        //            float? p19 = row.GetCell(18)?.ToString() == "" ? (float?)null : float.Parse(row.GetCell(18)?.ToString());

        //            Ticket ticke = new Ticket
        //            {
        //                P1 = row.GetCell(0)?.ToString() ?? string.Empty,
        //                P2 = row.GetCell(1)?.ToString() ?? string.Empty,
        //                P3 = row.GetCell(2)?.ToString() ?? string.Empty,
        //                P4 = row.GetCell(3)?.ToString() ?? string.Empty,
        //                P5 = row.GetCell(4)?.ToString() ?? string.Empty,
        //                P6 = row.GetCell(5)?.ToString() ?? string.Empty,
        //                P7 = row.GetCell(6)?.ToString() ?? string.Empty,
        //                P8 = row.GetCell(7)?.ToString() ?? string.Empty,
        //                P9 = row.GetCell(8)?.ToString() ?? string.Empty,
        //                P10 = row.GetCell(9)?.ToString() ?? string.Empty,
        //                P11 = row.GetCell(10)?.ToString() ?? string.Empty,
        //                P12 = row.GetCell(11)?.ToString() ?? string.Empty,
        //                P13 = specification,
        //                P14 = row.GetCell(13)?.ToString() ?? string.Empty,
        //                P15 = Convert.ToSingle(p15),
        //                P16 = p16,
        //                P17 = p17,
        //                P18 = row.GetCell(17)?.ToString() ?? string.Empty,
        //                P19 = p19,
        //                P20 = row.GetCell(19)?.ToString() ?? string.Empty,
        //                P21 = row.GetCell(20)?.ToString() ?? string.Empty,
        //                P22 = row.GetCell(21)?.ToString() ?? string.Empty,
        //                P23 = row.GetCell(22)?.ToString() ?? string.Empty,
        //                P24 = row.GetCell(23)?.ToString() ?? string.Empty,
        //                P25 = row.GetCell(24)?.ToString() ?? string.Empty,
        //                P26 = row.GetCell(25)?.ToString() ?? string.Empty,
        //                P27 = row.GetCell(26)?.ToString() ?? string.Empty,
        //                CompanyType = upload.CompanyType,
        //                ImportDate = upload.SelectedMonth,
        //                StartDate = DateTime.Now,
        //                EndDate = DateTime.Now,
        //            };
        //            users.Add(ticke);
        //        }
        //        try
        //        {
        //            // 分组统计数据
        //            var groupedData = users.GroupBy(u => new { u.P13, u.CompanyType, u.ImportDate })
        //            .Select(g =>
        //            {
        //                // 计算P15*P16的总和
        //                var sumP15P16 = g.Sum(item => item.P15 * item.P16);
        //                // 计算P15的总和
        //                var sumP15 = g.Sum(item => item.P15);
        //                // 计算结果（避免除零异常）
        //                var p19Value = sumP15 != 0 ? sumP15P16 / sumP15 : 0;

        //                return new Ticket
        //                {
        //                    P4 = g.First().P4,
        //                    P13 = g.Key.P13,
        //                    P15 = g.Sum(s=>s.P15),
        //                    P16 = g.First().P16,
        //                    P17 = sumP15 * p19Value,
        //                    P8 = g.First().P8,
        //                    P12 = g.First().P12,
        //                    P9 = g.First().P9,
        //                    P14 = g.First().P14,
        //                    CompanyType = upload.CompanyType,
        //                    ImportDate = upload.SelectedMonth,
        //                    StartDate = DateTime.Now.Date,
        //                    EndDate = DateTime.Now.Date,
        //                    P19 = p19Value  // 赋值计算结果
        //                };
        //            })
        //            .ToList();

        //            _db.Ado.BeginTran();

        //            //// 修复后的代码
        //            var latestRecords = _db.Queryable<Ticket>()
        //            // 筛选指定的公司类型和导入日期
        //            .Where(t => t.CompanyType == upload.CompanyType && t.ImportDate == upload.SelectedMonth)
        //            // 按 P13 分组，确保每组只取一条最新记录
        //            .GroupBy(t => t.P13)
        //            .Select(g => new Ticket
        //            {
        //                P13 = g.P13,
        //            })
        //            .ToList();

        //            // 建立P13到最新记录的映射
        //            var p13ToLatestRecord = latestRecords.ToDictionary(r => r.P13, r => r);
        //            foreach (var item in groupedData)
        //            {
        //                var existing = _db.Queryable<Ticket>()
        //                    .Where(u => u.P13 == item.P13 && u.ImportDate == upload.SelectedMonth && u.CompanyType == upload.CompanyType)
        //                    .First();
        //                if (existing != null)
        //                {
        //                    var ProductFlgResult = _db.Queryable<Ticket>().Where(t1 => t1.P13 == item.P13 && t1.ImportDate == upload.SelectedMonth && t1.CompanyType == upload.CompanyType)
        //                    // 第一个连接：Ticket与DirectoryClass通过规格关联（t1.P13 = t2.specs）
        //                    .LeftJoin<DirectoryClass>((t1, t2) => t1.P13 == t2.specs) // 需同时添加名称和规格的匹配条件
        //                    // 第二个连接：与ProductMarking通过大类关联（t2.bigclass = t3.BigClass）
        //                    .LeftJoin<ProductMarking>((t1, t2, t3) => t2.bigclass == t3.BigClass && t2.smallclass == t3.SubClass)
        //                    // 选择需要的字段，包括ProductMarking中的是否成品字段
        //                    .Select((t1, t2, t3) => new TicketResultDto
        //                    {
        //                        P13 = t1.P13, // Ticket表的规格
        //                        BigClass = t2.bigclass, // DirectoryClass表的大类
        //                        SubClass = t2.smallclass, // DirectoryClass表的小类
        //                        IsFinishedProduct = t3.ProductFlg // ProductMarking表的是否成品
        //                    })
        //                    .ToList();

        //                    var matchedItem = ProductFlgResult.FirstOrDefault(r => r.P13 == item.P13);
        //                    existing.ProductFlg = string.IsNullOrEmpty(matchedItem?.IsFinishedProduct) ? "否" : matchedItem.IsFinishedProduct;

        //                    //existing.ProductFlg = ProductFlgResult.FirstOrDefault(r => r.P13 == item.P13)?.IsFinishedProduct ?? "否"; // 默认值处理
        //                    // 检查是否存在该P13的更早记录
        //                    if (p13ToLatestRecord.TryGetValue(item.P13, out var latestRecord) && existing.ImportDate < item.ImportDate)
        //                    {
        //                        item.P19 = item.P16;
        //                    }
        //                    else
        //                    {
        //                        item.P19 = latestRecord?.P16 ?? null; // 默认值处理
        //                    }
        //                    item.P19 = existing.P19;
        //                    item.Id = existing.Id;
        //                    item.P4 = existing.P4; // 保留原有的P4值
        //                    item.ProductFlg = existing.ProductFlg; // 保留原有的ProductFlg值
        //                    item.P8 = existing.P8; // 保留原有的P8值
        //                    item.P12 = existing.P12; // 保留原有的P13值
        //                    item.P9 = existing.P9;
        //                    item.P14 = existing.P14;
        //                    item.P13 = existing.P13; // 保留原有的P13值
        //                    item.CompanyType = existing.CompanyType; // 保留原有的CompanyType值
        //                    item.ImportDate = existing.ImportDate; // 保留原有的ImportDate值
        //                    _db.Updateable(item).ExecuteCommand();
        //                }
        //                else
        //                {
        //                    // 新增：需要补充获取ProductFlg的逻辑
        //                    var newProductFlg = _db.Queryable<DirectoryClass>()
        //                        .Where(d => d.specs == item.P13)  //需同时添加名称和规格的匹配条件
        //                        .LeftJoin<ProductMarking>((d, p) => d.bigclass == p.BigClass && d.smallclass == p.SubClass)
        //                        .Select((d, p) => p.ProductFlg)
        //                        .ToList()
        //                        .FirstOrDefault();

        //                    item.P19 = item.P19;
        //                    string ProductFlg = string.IsNullOrEmpty(newProductFlg) ? "否" : newProductFlg;
        //                    item.ProductFlg = ProductFlg; // 给新记录赋值
        //                    _db.Insertable(item).ExecuteCommand();
        //                }
        //            }
        //            _db.Ado.CommitTran();
        //            //bool importFlg = Helper.ImportExcelToTicketData(upload, _db);

        //            return Ok("数据导入成功！");
        //        }
        //        catch (Exception EX)
        //        {
        //            _db.Ado.RollbackTran();
        //            throw new Exception("数据库操作失败" + EX.Message);
        //        }
        //    }
        //}
        #endregion
        #region
        public async Task<IActionResult> TicketIndex(UploadViewModel upload)
        {
            UploadViewModel upload2 = upload;
            if (upload2.File == null || upload2.File.Length == 0L)
            {
                return BadRequest("未提供文件");
            }
            if (!Path.GetExtension(upload2.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(upload2.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("只支持 .xls 和 .xlsx 文件");
            }
            List<Ticket> users = new List<Ticket>();
            using MemoryStream stream = new MemoryStream();
            upload2.File.CopyTo(stream);
            stream.Position = 0L;
            IWorkbook workbook;
            if (Path.GetExtension(upload2.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
            {
                workbook = new HSSFWorkbook(stream);
            }
            else
            {
                if (!Path.GetExtension(upload2.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("不支持的文件格式");
                }
                workbook = new XSSFWorkbook(stream, readOnly: false);
            }
            ISheet sheet = workbook.GetSheetAt(0);
            for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
            {
                IRow row = sheet.GetRow(rowIndex);
                if (row != null)
                {
                    string specification = row.GetCell(12)?.ToString() ?? string.Empty;
                    specification = specification.TrimEnd();
                    if (specification.EndsWith("-DY", StringComparison.OrdinalIgnoreCase))
                    {
                        specification = specification.Substring(0, specification.Length - 3);
                        specification = specification.TrimEnd();
                    }
                    if (specification.EndsWith("(guide)", StringComparison.OrdinalIgnoreCase))
                    {
                        specification = specification.Substring(0, specification.Length - 7);
                        specification = specification.TrimEnd();
                    }
                    string p2 = row.GetCell(14)?.ToString() ?? string.Empty;
                    if (string.IsNullOrEmpty(p2))
                    {
                        p2 = "0";
                    }
                    float? p3 = ((row.GetCell(15)?.ToString() == "") ? null : new float?(float.Parse(row.GetCell(15)?.ToString())));
                    float? p4 = ((row.GetCell(16)?.ToString() == "") ? null : new float?(float.Parse(row.GetCell(16)?.ToString())));
                    float? p5 = ((row.GetCell(18)?.ToString() == "") ? null : new float?(float.Parse(row.GetCell(18)?.ToString())));
                    Ticket ticke = new Ticket
                    {
                        P1 = (row.GetCell(0)?.ToString() ?? string.Empty),
                        P2 = (row.GetCell(1)?.ToString() ?? string.Empty),
                        P3 = (row.GetCell(2)?.ToString() ?? string.Empty),
                        P4 = (row.GetCell(3)?.ToString() ?? string.Empty),
                        P5 = (row.GetCell(4)?.ToString() ?? string.Empty),
                        P6 = (row.GetCell(5)?.ToString() ?? string.Empty),
                        P7 = (row.GetCell(6)?.ToString() ?? string.Empty),
                        P8 = (row.GetCell(7)?.ToString() ?? string.Empty),
                        P9 = (row.GetCell(8)?.ToString() ?? string.Empty),
                        P10 = (row.GetCell(9)?.ToString() ?? string.Empty),
                        P11 = (row.GetCell(10)?.ToString() ?? string.Empty),
                        P12 = (row.GetCell(11)?.ToString() ?? string.Empty),
                        P13 = specification,
                        P14 = (row.GetCell(13)?.ToString() ?? string.Empty),
                        P15 = Convert.ToSingle(p2),
                        P16 = p3,
                        P17 = p4,
                        P18 = (row.GetCell(17)?.ToString() ?? string.Empty),
                        P19 = p5,
                        P20 = (row.GetCell(19)?.ToString() ?? string.Empty),
                        P21 = (row.GetCell(20)?.ToString() ?? string.Empty),
                        P22 = (row.GetCell(21)?.ToString() ?? string.Empty),
                        P23 = (row.GetCell(22)?.ToString() ?? string.Empty),
                        P24 = (row.GetCell(23)?.ToString() ?? string.Empty),
                        P25 = (row.GetCell(24)?.ToString() ?? string.Empty),
                        P26 = (row.GetCell(25)?.ToString() ?? string.Empty),
                        P27 = (row.GetCell(26)?.ToString() ?? string.Empty),
                        CompanyType = upload2.CompanyType,
                        ImportDate = upload2.SelectedMonth,
                        StartDate = DateTime.Now,
                        EndDate = DateTime.Now
                    };
                    users.Add(ticke);
                }
            }
            try
            {
                List<Ticket> groupedData = (from u in users
                                            group u by new { u.P13, u.CompanyType, u.ImportDate }).Select(g =>
                                            {
                                                float? num = g.Sum((Ticket item) => item.P15 * item.P16);
                                                float num2 = g.Sum((Ticket item) => item.P15);
                                                float? num3 = ((num2 == 0f) ? new float?(0f) : (num / num2));
                                                return new Ticket
                                                {
                                                    P4 = g.First().P4,
                                                    P13 = g.Key.P13,
                                                    P15 = g.Sum((Ticket s) => s.P15),
                                                    P16 = g.First().P16,
                                                    P17 = num2 * num3,
                                                    P8 = g.First().P8,
                                                    P12 = g.First().P12,
                                                    P9 = g.First().P9,
                                                    P14 = g.First().P14,
                                                    CompanyType = upload2.CompanyType,
                                                    ImportDate = upload2.SelectedMonth,
                                                    StartDate = DateTime.Now.Date,
                                                    EndDate = DateTime.Now.Date,
                                                    P19 = num3
                                                };
                                            }).ToList();
                _db.Ado.BeginTran();
                List<Ticket> latestRecords = (from t in _db.Queryable<Ticket>()
                                              where t.CompanyType == upload2.CompanyType && t.ImportDate == upload2.SelectedMonth
                                              group t by t.P13 into g
                                              select new Ticket
                                              {
                                                  P13 = g.P13
                                              }).ToList();
                Dictionary<string, Ticket> p13ToLatestRecord = latestRecords.ToDictionary((Ticket r) => r.P13, (Ticket r) => r);
                foreach (Ticket item2 in groupedData)
                {
                    Ticket existing = (from u in _db.Queryable<Ticket>()
                                       where u.P13 == item2.P13 && u.ImportDate == upload2.SelectedMonth && u.CompanyType == upload2.CompanyType
                                       select u).First();
                    if (existing != null)
                    {
                        List<TicketResultDto> ProductFlgResult = (from t1 in _db.Queryable<Ticket>()
                                                                  where t1.P13 == item2.P13 && t1.ImportDate == upload2.SelectedMonth && t1.CompanyType == upload2.CompanyType
                                                                  select t1).LeftJoin((Ticket t1, DirectoryClass t2) => t1.P13 == t2.specs).LeftJoin((Ticket t1, DirectoryClass t2, ProductMarking t3) => t2.bigclass == t3.BigClass && t2.smallclass == t3.SubClass).Select((Ticket t1, DirectoryClass t2, ProductMarking t3) => new TicketResultDto
                                                                  {
                                                                      P13 = t1.P13,
                                                                      BigClass = t2.bigclass,
                                                                      SubClass = t2.smallclass,
                                                                      IsFinishedProduct = t3.ProductFlg
                                                                  })
                            .ToList();
                        TicketResultDto matchedItem = ProductFlgResult.FirstOrDefault((TicketResultDto r) => r.P13 == item2.P13);
                        existing.ProductFlg = (string.IsNullOrEmpty(matchedItem?.IsFinishedProduct) ? "否" : matchedItem.IsFinishedProduct);
                        if (p13ToLatestRecord.TryGetValue(item2.P13, out var latestRecord) && existing.ImportDate < item2.ImportDate)
                        {
                            item2.P19 = item2.P16;
                        }
                        else
                        {
                            item2.P19 = latestRecord?.P16 ?? null;
                        }
                        item2.P19 = existing.P19;
                        item2.Id = existing.Id;
                        item2.P4 = existing.P4;
                        item2.ProductFlg = existing.ProductFlg;
                        item2.P8 = existing.P8;
                        item2.P12 = existing.P12;
                        item2.P9 = existing.P9;
                        item2.P14 = existing.P14;
                        item2.P13 = existing.P13;
                        item2.CompanyType = existing.CompanyType;
                        item2.ImportDate = existing.ImportDate;
                        _db.Updateable(item2).ExecuteCommand();
                    }
                    else
                    {
                        string newProductFlg = (from d in _db.Queryable<DirectoryClass>()
                                                where d.specs == item2.P13
                                                select d).LeftJoin((DirectoryClass d, ProductMarking p) => d.bigclass == p.BigClass && d.smallclass == p.SubClass).Select((DirectoryClass d, ProductMarking p) => p.ProductFlg).ToList()
                            .FirstOrDefault();
                        item2.P19 = item2.P19;
                        string ProductFlg = (string.IsNullOrEmpty(newProductFlg) ? "否" : newProductFlg);
                        item2.ProductFlg = ProductFlg;
                        _db.Insertable(item2).ExecuteCommand();
                    }
                }
                _db.Ado.CommitTran();
                Helper.ImportExcelToTicketData(upload2, _db);
                return Ok("数据导入成功！");
            }
            catch (Exception EX)
            {
                _db.Ado.RollbackTran();
                throw new Exception("数据库操作失败" + EX.Message);
            }
        }
        #endregion
        [HttpPost]
        #region
        //public async Task<IActionResult> WarehouseIndex(UploadViewModel upload)
        //{
        //    if (upload.File == null || upload.File.Length == 0)
        //    {
        //        return BadRequest("未提供文件");
        //    }
        //    if (!Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        //    {
        //        return BadRequest("只支持 .xls 和 .xlsx 文件");
        //    }

        //    var users = new List<Warehouse>();

        //    using (var stream = new MemoryStream())
        //    {
        //        upload.File.CopyTo(stream);
        //        stream.Position = 0;
        //        IWorkbook workbook = null;
        //        if (Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
        //        {
        //            workbook = new HSSFWorkbook(stream);
        //        }
        //        else if (Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        //        {
        //            workbook = new XSSFWorkbook(stream);// 处理新版Excel
        //        }
        //        else
        //        {
        //            return BadRequest("不支持的文件格式");
        //        }

        //        ISheet sheet = workbook.GetSheetAt(0);

        //        for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
        //        {
        //            IRow row = sheet.GetRow(rowIndex);
        //            if (row == null)
        //            {
        //                continue;
        //            }
        //            string specification = row.GetCell(5)?.ToString() ?? string.Empty; // 规格

        //            specification = specification.TrimEnd(); // 移除末尾空格

        //            // 检查末尾是否有“-DY”并移除
        //            if (specification.EndsWith("-DY", StringComparison.OrdinalIgnoreCase))
        //            {
        //                specification = specification.Substring(0, specification.Length - 3);
        //                // 移除可能残留的空格
        //                specification = specification.TrimEnd();
        //            }
        //            // 检查末尾是否有“(guide)”并移除
        //            if (specification.EndsWith("(guide)", StringComparison.OrdinalIgnoreCase))
        //            {
        //                specification = specification.Substring(0, specification.Length - 7);
        //                // 移除可能残留的空格
        //                specification = specification.TrimEnd();
        //            }
        //            DateOnly? date = GetDateOnlyFromCell(row.GetCell(0));
        //            Warehouse warehouse = new Warehouse
        //            {
        //                Date = date,
        //                P1 = row.GetCell(1)?.ToString() ?? string.Empty,
        //                P2 = row.GetCell(2)?.ToString() ?? string.Empty,
        //                P3 = row.GetCell(3)?.ToString() ?? string.Empty,
        //                P4 = row.GetCell(4)?.ToString() ?? string.Empty,
        //                P5 = specification,
        //                P6 = row.GetCell(6)?.ToString() ?? string.Empty,
        //                P7 = row.GetCell(7)?.ToString() ?? string.Empty,
        //                P8 = row.GetCell(8)?.ToString() ?? string.Empty,
        //                P9 = row.GetCell(9)?.ToString() ?? string.Empty,
        //                P10 = row.GetCell(10)?.ToString() == "" ? 0 : Convert.ToSingle(row.GetCell(10)?.ToString()),
        //                P11 = row.GetCell(11)?.ToString() == "" ? 0 : Convert.ToSingle(row.GetCell(11)?.ToString()),
        //                P12 = row.GetCell(12)?.ToString() == "" ? 0 : Convert.ToSingle(row.GetCell(12)?.ToString()),
        //                P13 = row.GetCell(13)?.ToString() == "" ? 0 : Convert.ToSingle(row.GetCell(13)?.ToString()),
        //                P14 = row.GetCell(14)?.ToString() == "" ? 0 : Convert.ToSingle(row.GetCell(14)?.ToString()),
        //                P15 = row.GetCell(15)?.ToString() == "" ? 0 : Convert.ToSingle(row.GetCell(15)?.ToString()),
        //                P16 = row.GetCell(16)?.ToString() ?? string.Empty,
        //                P17 = row.GetCell(17)?.ToString() ?? string.Empty,
        //                P18 = row.GetCell(18)?.ToString() ?? string.Empty,
        //                P19 = row.GetCell(19)?.ToString() ?? string.Empty,
        //                P20 = row.GetCell(20)?.ToString() ?? string.Empty,
        //                P21 = row.GetCell(21)?.ToString() ?? string.Empty,
        //                P22 = row.GetCell(22)?.ToString() ?? string.Empty,
        //                P23 = row.GetCell(23)?.ToString() ?? string.Empty,
        //                P24 = row.GetCell(24)?.ToString() ?? string.Empty,
        //                P25 = row.GetCell(25)?.ToString() ?? string.Empty,
        //                P26 = row.GetCell(26)?.ToString() ?? string.Empty,
        //                P27 = row.GetCell(27)?.ToString() ?? string.Empty,
        //                P28 = row.GetCell(28)?.ToString() ?? string.Empty,
        //                P29 = row.GetCell(29)?.ToString() ?? string.Empty,
        //                CompanyType = upload.CompanyType,
        //                ImportDate = upload.SelectedMonth,
        //                StartDate = DateTime.Now,
        //                EndDate = DateTime.Now,
        //            };
        //            users.Add(warehouse);
        //        }
        //        try
        //        {
        //            // 分组统计数据
        //            //var groupedData = users.GroupBy(u => new { u.P4, u.P5 })
        //            //    .Select(g => new Warehouse
        //            //    {
        //            //        P4 = g.Key.P4,
        //            //        P5 = g.Key.P5,
        //            //        P6 = g.First().P6,
        //            //        P28 = g.First().P28,
        //            //        P10 = g.Sum(u => u.P10),
        //            //        P12 = g.Sum(u => u.P12),
        //            //        P14 = g.Sum(u => u.P10 + u.P12),
        //            //        P15 = g.Sum(u => u.P11 + u.P13),
        //            //        CompanyType = upload.CompanyType,
        //            //        ImportDate = upload.SelectedMonth,
        //            //        Date = g.Min(u => u.Date)
        //            //    })
        //            //    .ToList();

        //            var groupedData = users
        //            .GroupBy(u => new { u.P4, u.P5 })
        //            .Select(g => new Warehouse
        //            {
        //                P4 = g.Key.P4,
        //                P5 = g.Key.P5,
        //                P6 = g.FirstOrDefault()?.P6,
        //                // 优先取分组中除第一个元素外的非空P28
        //                P28 = g.Skip(1)
        //                    .Where(u => u.P28 != null)
        //                    .Select(u => u.P28)
        //                    .FirstOrDefault(),
        //                P29 = g.Skip(1).Where(u => u.P29 != null)
        //                    .Select(u => u.P29)
        //                    .FirstOrDefault(),
        //                P10 = g.Sum(u => u.P10),
        //                P12 = g.Sum(u => u.P12),
        //                P14 = g.Sum(u => (u.P10) + (u.P12)),
        //                P15 = g.Sum(u => (u.P11) + (u.P13)),
        //                CompanyType = upload?.CompanyType,
        //                ImportDate = upload.SelectedMonth,
        //                Date = g.Where(u => u.P10 != 0 || u.P12 != 0)
        //               .Select(u => u.Date)
        //               .FirstOrDefault()
        //            })
        //            .ToList();


        //            _db.Ado.BeginTran();
        //            foreach (var item in groupedData)
        //            {
        //                // 检查记录是否已存在
        //                var existing = _db.Queryable<Warehouse>()
        //                    .Where(x =>
        //                        x.P4 == item.P4 &&
        //                        x.P5 == item.P5 &&
        //                        x.CompanyType == item.CompanyType &&
        //                        x.ImportDate == item.ImportDate)
        //                    .First();

        //                if (existing != null)
        //                {
        //                    var ProductFlgResult = _db.Queryable<Warehouse>().Where(t1 => t1.P5 == item.P5)
        //                    // 第一个连接：Ticket与DirectoryClass通过规格关联（t1.P13 = t2.specs）
        //                    .LeftJoin<DirectoryClass>((t1, t2) => t1.P5 == t2.specs && t1.P4 == t2.material)
        //                    // 第二个连接：与ProductMarking通过大类关联（t2.bigclass = t3.BigClass）
        //                    .LeftJoin<ProductMarking>((t1, t2, t3) => t2.bigclass == t3.BigClass && t2.smallclass == t3.SubClass)
        //                    // 选择需要的字段，包括ProductMarking中的是否成品字段
        //                    .Select((t1, t2, t3) => new TicketResultDto
        //                    {
        //                        P13 = t1.P5, // Ticket表的规格
        //                        BigClass = t2.bigclass, // DirectoryClass表的大类
        //                        SubClass = t2.smallclass, // DirectoryClass表的小类
        //                        IsFinishedProduct = t3.ProductFlg // ProductMarking表的是否成品
        //                    })
        //                    .ToList();
        //                    var matchedItem = ProductFlgResult.FirstOrDefault(r => r.P13 == item.P5);
        //                    existing.ProductFlg = string.IsNullOrEmpty(matchedItem?.IsFinishedProduct) ? "否" : matchedItem.IsFinishedProduct;
        //                    //existing.ProductFlg = ProductFlgResult.FirstOrDefault(r => r.P13 == item.P5)?.IsFinishedProduct ?? "否"; // 默认值处理

        //                    item.P13 = existing.P13;
        //                    item.Id = existing.Id;
        //                    item.Date = existing.Date; // 保留原有的日期值
        //                    item.ProductFlg = existing.ProductFlg; // 保留原有的ProductFlg值
        //                    item.P29 = existing.P29; // 保留原有的P29值

        //                    _db.Updateable(item).ExecuteCommand();
        //                }
        //                else
        //                {
        //                    // 新增：需要补充获取ProductFlg的逻辑
        //                    var newProductFlg = _db.Queryable<DirectoryClass>()
        //                        .Where(d => d.specs == item.P5 && d.material == item.P4)
        //                        .LeftJoin<ProductMarking>((d, p) => d.bigclass == p.BigClass && d.smallclass == p.SubClass)
        //                        .Select((d, p) => p.ProductFlg)
        //                        .ToList()
        //                        .FirstOrDefault();
        //                    // 同时处理 null 和空字符串的情况
        //                    string ProductFlg = string.IsNullOrEmpty(newProductFlg) ? "否" : newProductFlg;
        //                    item.ProductFlg = ProductFlg; // 给新记录赋值

        //                    _db.Insertable(item).ExecuteCommand();
        //                }
        //            }
        //            _db.Ado.CommitTran();

        //            bool importFlg = Helper.ImportExcelToWaraHouseData(upload, _db);
        //            return Ok("数据导入成功！");
        //        }
        //        catch (Exception EX)
        //        {
        //            _db.Ado.RollbackTran();
        //            throw new Exception("数据库操作失败" + EX.Message);
        //        }
        //    }
        //}
        #endregion
        public async Task<IActionResult> WarehouseIndex(UploadViewModel upload)
        {
            UploadViewModel upload2 = upload;
            if (upload2.File == null || upload2.File.Length == 0L)
            {
                return BadRequest("未提供文件");
            }
            if (!Path.GetExtension(upload2.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(upload2.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("只支持 .xls 和 .xlsx 文件");
            }
            List<Warehouse> users = new List<Warehouse>();
            using MemoryStream stream = new MemoryStream();
            upload2.File.CopyTo(stream);
            stream.Position = 0L;
            IWorkbook workbook;
            if (Path.GetExtension(upload2.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
            {
                workbook = new HSSFWorkbook(stream);
            }
            else
            {
                if (!Path.GetExtension(upload2.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("不支持的文件格式");
                }
                workbook = new XSSFWorkbook(stream, readOnly: false);
            }
            ISheet sheet = workbook.GetSheetAt(0);
            for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
            {
                IRow row = sheet.GetRow(rowIndex);
                if (row != null)
                {
                    string specification = row.GetCell(5)?.ToString() ?? string.Empty;
                    specification = specification.TrimEnd();
                    if (specification.EndsWith("-DY", StringComparison.OrdinalIgnoreCase))
                    {
                        specification = specification.Substring(0, specification.Length - 3);
                        specification = specification.TrimEnd();
                    }
                    if (specification.EndsWith("(guide)", StringComparison.OrdinalIgnoreCase))
                    {
                        specification = specification.Substring(0, specification.Length - 7);
                        specification = specification.TrimEnd();
                    }
                    DateOnly? date = GetDateOnlyFromCell(row.GetCell(0));
                    Warehouse warehouse = new Warehouse
                    {
                        Date = date,
                        P1 = (row.GetCell(1)?.ToString() ?? string.Empty),
                        P2 = (row.GetCell(2)?.ToString() ?? string.Empty),
                        P3 = (row.GetCell(3)?.ToString() ?? string.Empty),
                        P4 = (row.GetCell(4)?.ToString() ?? string.Empty),
                        P5 = specification,
                        P6 = (row.GetCell(6)?.ToString() ?? string.Empty),
                        P7 = (row.GetCell(7)?.ToString() ?? string.Empty),
                        P8 = (row.GetCell(8)?.ToString() ?? string.Empty),
                        P9 = (row.GetCell(9)?.ToString() ?? string.Empty),
                        P10 = ((row.GetCell(10)?.ToString() == "") ? 0f : Convert.ToSingle(row.GetCell(10)?.ToString())),
                        P11 = ((row.GetCell(11)?.ToString() == "") ? 0f : Convert.ToSingle(row.GetCell(11)?.ToString())),
                        P12 = ((row.GetCell(12)?.ToString() == "") ? 0f : Convert.ToSingle(row.GetCell(12)?.ToString())),
                        P13 = ((row.GetCell(13)?.ToString() == "") ? 0f : Convert.ToSingle(row.GetCell(13)?.ToString())),
                        P14 = ((row.GetCell(14)?.ToString() == "") ? 0f : Convert.ToSingle(row.GetCell(14)?.ToString())),
                        P15 = ((row.GetCell(15)?.ToString() == "") ? 0f : Convert.ToSingle(row.GetCell(15)?.ToString())),
                        P16 = (row.GetCell(16)?.ToString() ?? string.Empty),
                        P17 = (row.GetCell(17)?.ToString() ?? string.Empty),
                        P18 = (row.GetCell(18)?.ToString() ?? string.Empty),
                        P19 = (row.GetCell(19)?.ToString() ?? string.Empty),
                        P20 = (row.GetCell(20)?.ToString() ?? string.Empty),
                        P21 = (row.GetCell(21)?.ToString() ?? string.Empty),
                        P22 = (row.GetCell(22)?.ToString() ?? string.Empty),
                        P23 = (row.GetCell(23)?.ToString() ?? string.Empty),
                        P24 = (row.GetCell(24)?.ToString() ?? string.Empty),
                        P25 = (row.GetCell(25)?.ToString() ?? string.Empty),
                        P26 = (row.GetCell(26)?.ToString() ?? string.Empty),
                        P27 = (row.GetCell(27)?.ToString() ?? string.Empty),
                        P28 = (row.GetCell(28)?.ToString() ?? string.Empty),
                        P29 = (row.GetCell(29)?.ToString() ?? string.Empty),
                        CompanyType = upload2.CompanyType,
                        ImportDate = upload2.SelectedMonth,
                        StartDate = DateTime.Now,
                        EndDate = DateTime.Now
                    };
                    users.Add(warehouse);
                }
            }
            try
            {
                List<Warehouse> groupedData = (from u in users
                                               group u by new { u.P4, u.P5 } into g
                                               select new Warehouse
                                               {
                                                   P4 = g.Key.P4,
                                                   P5 = g.Key.P5,
                                                   P6 = g.FirstOrDefault()?.P6,
                                                   P28 = (from u in g.Skip(1)
                                                          where u.P28 != null
                                                          select u.P28).FirstOrDefault(),
                                                   P29 = (from u in g.Skip(1)
                                                          where u.P29 != null
                                                          select u.P29).FirstOrDefault(),
                                                   P10 = g.Sum((Warehouse u) => u.P10),
                                                   P12 = g.Sum((Warehouse u) => u.P12),
                                                   P14 = g.Sum((Warehouse u) => u.P10 + u.P12),
                                                   P15 = g.Sum((Warehouse u) => u.P11 + u.P13),
                                                   CompanyType = upload2?.CompanyType,
                                                   ImportDate = upload2.SelectedMonth,
                                                   Date = (from u in g
                                                           where u.P10 != 0f || u.P12 != 0f
                                                           select u.Date).FirstOrDefault()
                                               }).ToList();
                _db.Ado.BeginTran();
                foreach (Warehouse item in groupedData)
                {
                    Warehouse existing = (from x in _db.Queryable<Warehouse>()
                                          where x.P4 == item.P4 && x.P5 == item.P5 && x.CompanyType == item.CompanyType && x.ImportDate == item.ImportDate
                                          select x).First();
                    if (existing != null)
                    {
                        List<TicketResultDto> ProductFlgResult = (from t1 in _db.Queryable<Warehouse>()
                                                                  where t1.P5 == item.P5
                                                                  select t1).LeftJoin((Warehouse t1, DirectoryClass t2) => t1.P5 == t2.specs && t1.P4 == t2.material).LeftJoin((Warehouse t1, DirectoryClass t2, ProductMarking t3) => t2.bigclass == t3.BigClass && t2.smallclass == t3.SubClass).Select((Warehouse t1, DirectoryClass t2, ProductMarking t3) => new TicketResultDto
                                                                  {
                                                                      P13 = t1.P5,
                                                                      BigClass = t2.bigclass,
                                                                      SubClass = t2.smallclass,
                                                                      IsFinishedProduct = t3.ProductFlg
                                                                  })
                            .ToList();
                        TicketResultDto matchedItem = ProductFlgResult.FirstOrDefault((TicketResultDto r) => r.P13 == item.P5);
                        existing.ProductFlg = (string.IsNullOrEmpty(matchedItem?.IsFinishedProduct) ? "否" : matchedItem.IsFinishedProduct);
                        item.P13 = existing.P13;
                        item.Id = existing.Id;
                        item.Date = existing.Date;
                        item.ProductFlg = existing.ProductFlg;
                        item.P29 = existing.P29;
                        _db.Updateable(item).ExecuteCommand();
                    }
                    else
                    {
                        string newProductFlg = (from d in _db.Queryable<DirectoryClass>()
                                                where d.specs == item.P5 && d.material == item.P4
                                                select d).LeftJoin((DirectoryClass d, ProductMarking p) => d.bigclass == p.BigClass && d.smallclass == p.SubClass).Select((DirectoryClass d, ProductMarking p) => p.ProductFlg).ToList()
                            .FirstOrDefault();
                        string ProductFlg = (string.IsNullOrEmpty(newProductFlg) ? "否" : newProductFlg);
                        item.ProductFlg = ProductFlg;
                        _db.Insertable(item).ExecuteCommand();
                    }
                }
                _db.Ado.CommitTran();
                Helper.ImportExcelToWaraHouseData(upload2, _db);
                return Ok("数据导入成功！");
            }
            catch (Exception EX)
            {
                _db.Ado.RollbackTran();
                throw new Exception("数据库操作失败" + EX.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DirectorIndex(UploadViewModel upload)
        {
            if (upload.File == null || upload.File.Length == 0)
            {
                return BadRequest("未提供文件");
            }
            if (!Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("只支持 .xls 和 .xlsx 文件");
            }

            var users = new List<DirectoryClass>();

            using (var stream = new MemoryStream())
            {
                upload.File.CopyTo(stream);
                stream.Position = 0;
                IWorkbook workbook = null;
                if (Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new HSSFWorkbook(stream);
                }
                else if (Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new XSSFWorkbook(stream);// 处理新版Excel
                }
                else
                {
                    return BadRequest("不支持的文件格式");
                }
                //_db.Ado.BeginTran();
                ISheet sheet = workbook.GetSheetAt(0);

                for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
                {
                    IRow row = sheet.GetRow(rowIndex);
                    if (row == null)
                    {
                        continue;
                    }

                    DirectoryClass directoryClass = new DirectoryClass
                    {
                        receiptno = row.GetCell(0)?.ToString() ?? string.Empty,
                        material = row.GetCell(1)?.ToString() ?? string.Empty,
                        specs = row.GetCell(2)?.ToString() ?? string.Empty,
                        unit = row.GetCell(3)?.ToString() ?? string.Empty,
                        bigclass = row.GetCell(4)?.ToString() ?? string.Empty,
                        smallclass = row.GetCell(5)?.ToString() ?? string.Empty,
                    };
                    users.Add(directoryClass);
                }
                try
                {

                    _db.Insertable(users).ExecuteCommand();
                }
                catch (Exception ex)
                {
                    //_db.Ado.RollbackTran();
                    Debug.WriteLine($"数据库操作失败: {ex.Message}");
                }

                return Ok("数据导入成功！");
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

        [HttpPost]
        public async Task<IActionResult> ProductMarkingIndex(UploadViewModel upload)
        {
            if (upload.File == null || upload.File.Length == 0)
            {
                return BadRequest("未提供文件");
            }
            if (!Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase) && !Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("只支持 .xls 和 .xlsx 文件");
            }

            var users = new List<ProductMarking>();

            using (var stream = new MemoryStream())
            {
                upload.File.CopyTo(stream);
                stream.Position = 0;
                IWorkbook workbook = null;
                if (Path.GetExtension(upload.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new HSSFWorkbook(stream);
                }
                else if (Path.GetExtension(upload.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    workbook = new XSSFWorkbook(stream);// 处理新版Excel
                }
                else
                {
                    return BadRequest("不支持的文件格式");
                }
                //_db.Ado.BeginTran();
                ISheet sheet = workbook.GetSheetAt(0);

                for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
                {
                    IRow row = sheet.GetRow(rowIndex);
                    if (row == null)
                    {
                        continue;
                    }

                    ProductMarking directoryClass = new ProductMarking
                    {
                        BigClass = row.GetCell(0)?.ToString() ?? string.Empty,
                        SubClass = row.GetCell(1)?.ToString() ?? string.Empty,
                        ProductFlg = row.GetCell(2)?.ToString() ?? string.Empty,
                    };
                    users.Add(directoryClass);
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
        }
    }
}

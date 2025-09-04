using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Org.BouncyCastle.Crypto.Prng.Drbg;
using SixLabors.ImageSharp.PixelFormats;
using SqlSugar;
using System.Diagnostics;
using System.Globalization;

namespace InventoryManagement
{
    public class Helper
    {
        #region
        //public static bool ImportExcelToTicketData(UploadViewModel upload, ISqlSugarClient _db)
        //{
        //    var users = new List<Ticketcomplete>();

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
        //            workbook = new XSSFWorkbook(stream);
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

        //            Ticketcomplete ticketcomplete = new Ticketcomplete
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
        //            users.Add(ticketcomplete);
        //        }
        //        try
        //        {
        //            var groupedData = users.GroupBy(u => new { u.P8, u.P13, u.CompanyType, u.ImportDate })  //添加公司
        //           .Select(g =>
        //           {
        //               // 计算P15*P16的总和
        //               var sumP15P16 = g.Sum(item => item.P15 * item.P16);
        //               // 计算P15的总和
        //               var sumP15 = g.Sum(item => item.P15);
        //               // 计算结果（避免除零异常）
        //               var p19Value = sumP15 != 0 ? sumP15P16 / sumP15 : 0;

        //               return new Ticketcomplete
        //               {
        //                   P4 = g.First().P4,
        //                   P13 = g.Key.P13,
        //                   P15 = g.Sum(s => s.P15),
        //                   P16 = g.First().P16,
        //                   P17 = sumP15 * p19Value,
        //                   P8 = g.Key.P8,
        //                   P12 = g.First().P12,
        //                   P9 = g.First().P9,
        //                   P14 = g.First().P14,
        //                   CompanyType = upload.CompanyType,
        //                   ImportDate = upload.SelectedMonth,
        //                   StartDate = DateTime.Now.Date,
        //                   EndDate = DateTime.Now.Date,
        //                   P19 = p19Value  // 赋值计算结果
        //               };
        //           })
        //           .ToList();

        //            _db.Ado.BeginTran();

        //            //// 修复后的代码
        //            var latestRecords = _db.Queryable<Ticketcomplete>()
        //            // 筛选指定的公司类型和导入日期
        //            .Where(t => t.CompanyType == upload.CompanyType && t.ImportDate == upload.SelectedMonth)
        //            // 按 P13 分组，确保每组只取一条最新记录
        //            .GroupBy(t => new { t.P8, t.P13 } )
        //            .Select(g => new Ticketcomplete
        //            {
        //                P8 = g.P8,
        //                P13 = g.P13,
        //            })
        //            .ToList();

        //            // 建立P13到最新记录的映射
        //            var p13ToLatestRecord = latestRecords.ToDictionary(r => new { r.P8, r.P13 }, r => r);
        //            foreach (var item in groupedData)
        //            {
        //                var existing = _db.Queryable<Ticketcomplete>()
        //                    .Where(u => u.P13 == item.P13 && u.P8 == item.P8 && u.ImportDate == upload.SelectedMonth && u.CompanyType == upload.CompanyType)
        //                    .First();
        //                if (existing != null)
        //                {
        //                    var ProductFlgResult = _db.Queryable<Ticketcomplete>().Where(t1 => t1.P13 == item.P13 && t1.P8 == item.P8 && t1.ImportDate == upload.SelectedMonth && t1.CompanyType == upload.CompanyType)
        //                    // 第一个连接：Ticket与DirectoryClass通过规格关联（t1.P13 = t2.specs）
        //                    .LeftJoin<DirectoryClass>((t1, t2) => t1.P13 == t2.specs) // 需同时添加名称和规格的匹配条件
        //                    // 第二个连接：与ProductMarking通过大类关联（t2.bigclass = t3.BigClass）
        //                    .LeftJoin<ProductMarking>((t1, t2, t3) => t2.bigclass == t3.BigClass && t2.smallclass == t3.SubClass)
        //                    // 选择需要的字段，包括ProductMarking中的是否成品字段
        //                    .Select((t1, t2, t3) => new TicketResultDto
        //                    {
        //                        P8  = t1.P8,
        //                        P13 = t1.P13, // Ticket表的规格
        //                        BigClass = t2.bigclass, // DirectoryClass表的大类
        //                        SubClass = t2.smallclass, // DirectoryClass表的小类
        //                        IsFinishedProduct = t3.ProductFlg // ProductMarking表的是否成品
        //                    })
        //                    .ToList();

        //                    var matchedItem = ProductFlgResult.FirstOrDefault(r => r.P13 == item.P13 && r.P8 == item.P8);
        //                    existing.ProductFlg = string.IsNullOrEmpty(matchedItem?.IsFinishedProduct) ? "否" : matchedItem.IsFinishedProduct;

        //                    //existing.ProductFlg = ProductFlgResult.FirstOrDefault(r => r.P13 == item.P13)?.IsFinishedProduct ?? "否"; // 默认值处理
        //                    // 检查是否存在该P13的更早记录
        //                    if (p13ToLatestRecord.TryGetValue(new { item.P8, item.P13 }, out var latestRecord) && existing.ImportDate < item.ImportDate)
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

        //            _db.Insertable(users).ExecuteCommand();
        //            return true;
        //        }
        //        catch (Exception ex)
        //        {
        //            Debug.WriteLine($"数据库操作失败: {ex.Message}");
        //            return false;
        //        }
        //    }
        //}
        #endregion
        public static bool ImportExcelToTicketData(UploadViewModel upload, ISqlSugarClient _db)
        {
            UploadViewModel upload2 = upload;
            List<Ticketcomplete> users = new List<Ticketcomplete>();
            using MemoryStream stream = new MemoryStream();
            upload2.File.CopyTo(stream);
            stream.Position = 0L;
            IWorkbook workbook = null;
            if (Path.GetExtension(upload2.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
            {
                workbook = new HSSFWorkbook(stream);
            }
            else if (Path.GetExtension(upload2.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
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
                    Ticketcomplete ticketcomplete = new Ticketcomplete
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
                    users.Add(ticketcomplete);
                }
            }
            try
            {
                List<Ticketcomplete> groupedData = (from u in users
                                                    group u by new { u.P13, u.CompanyType, u.ImportDate }).Select(g =>
                                                    {
                                                        float? num = g.Sum((Ticketcomplete item) => item.P15 * item.P16);
                                                        float num2 = g.Sum((Ticketcomplete item) => item.P15);
                                                        float? num3 = ((num2 == 0f) ? new float?(0f) : (num / num2));
                                                        return new Ticketcomplete
                                                        {
                                                            P4 = g.First().P4,
                                                            P13 = g.Key.P13,
                                                            P15 = g.Sum((Ticketcomplete s) => s.P15),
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
                List<Ticketcomplete> latestRecords = (from t in _db.Queryable<Ticketcomplete>()
                                                      where t.CompanyType == upload2.CompanyType && t.ImportDate == upload2.SelectedMonth
                                                      group t by t.P13 into g
                                                      select new Ticketcomplete
                                                      {
                                                          P13 = g.P13
                                                      }).ToList();
                Dictionary<string, Ticketcomplete> p13ToLatestRecord = latestRecords.ToDictionary((Ticketcomplete r) => r.P13, (Ticketcomplete r) => r);
                foreach (Ticketcomplete item2 in groupedData)
                {
                    Ticketcomplete existing = (from u in _db.Queryable<Ticketcomplete>()
                                               where u.P13 == item2.P13 && u.ImportDate == upload2.SelectedMonth && u.CompanyType == upload2.CompanyType
                                               select u).First();
                    if (existing != null)
                    {
                        List<TicketResultDto> ProductFlgResult = (from t1 in _db.Queryable<Ticketcomplete>()
                                                                  where t1.P13 == item2.P13 && t1.ImportDate == upload2.SelectedMonth && t1.CompanyType == upload2.CompanyType
                                                                  select t1).LeftJoin((Ticketcomplete t1, DirectoryClass t2) => t1.P13 == t2.specs).LeftJoin((Ticketcomplete t1, DirectoryClass t2, ProductMarking t3) => t2.bigclass == t3.BigClass && t2.smallclass == t3.SubClass).Select((Ticketcomplete t1, DirectoryClass t2, ProductMarking t3) => new TicketResultDto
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
                _db.Insertable(users).ExecuteCommand();
                return true;
            }
            catch (Exception)
            {
                return false;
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
        #region
        //public static bool ImportExcelToWaraHouseData(UploadViewModel upload, ISqlSugarClient _db)
        //{
        //    var users = new List<WarehouseComplete>();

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
        //            workbook = new XSSFWorkbook(stream);
        //        }

        //        ISheet sheet = workbook.GetSheetAt(0);

        //        for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
        //        {
        //            IRow row = sheet.GetRow(rowIndex);
        //            if (row == null)
        //            {
        //                continue;
        //            }

        //            DateOnly? date = GetDateOnlyFromCell(row.GetCell(0));

        //            float? p10 = row.GetCell(10)?.ToString() == "" ? (float?)0.0 : float.Parse(row.GetCell(10)?.ToString());
        //            float? p11 = row.GetCell(11)?.ToString() == "" ? (float?)0.0 : float.Parse(row.GetCell(11)?.ToString());
        //            float? p12 = row.GetCell(12)?.ToString() == "" ? (float?)0.0 : float.Parse(row.GetCell(12)?.ToString());
        //            float? p13 = row.GetCell(13)?.ToString() == "" ? (float?)0.0 : float.Parse(row.GetCell(13)?.ToString());
        //            float? p14 = p10 + p12;
        //            float? p15 = row.GetCell(15)?.ToString() == "" ? (float?)0.0 : float.Parse(row.GetCell(15)?.ToString());
        //            Debug.WriteLine($"p10: {p10}, p12: {p12}, p14: {p14}");
        //            WarehouseComplete warehouseComplete = new WarehouseComplete
        //            {
        //                Date = date,
        //                P1 = row.GetCell(1)?.ToString() ?? string.Empty,
        //                P2 = row.GetCell(2)?.ToString() ?? string.Empty,
        //                P3 = row.GetCell(3)?.ToString() ?? string.Empty,
        //                P4 = row.GetCell(4)?.ToString() ?? string.Empty,
        //                P5 = row.GetCell(5)?.ToString() ?? string.Empty,
        //                P6 = row.GetCell(6)?.ToString() ?? string.Empty,
        //                P7 = row.GetCell(7)?.ToString() ?? string.Empty,
        //                P8 = row.GetCell(8)?.ToString() ?? string.Empty,
        //                P9 = row.GetCell(9)?.ToString() ?? string.Empty,
        //                P10 = p10,
        //                P11 = p11,
        //                P12 = p12,
        //                P13 = p13,
        //                P14 = p14,
        //                P15 = p15,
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
        //            users.Add(warehouseComplete);
        //        }
        //        try
        //        {
        //            var groupedData = users
        //            .GroupBy(u => new { u.P4, u.P5 })
        //            .Select(g => new WarehouseComplete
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
        //                var existing = _db.Queryable<WarehouseComplete>()
        //                    .Where(x =>
        //                        x.P4 == item.P4 &&
        //                        x.P5 == item.P5 &&
        //                        x.CompanyType == item.CompanyType &&
        //                        x.ImportDate == item.ImportDate)
        //                    .First();

        //                if (existing != null)
        //                {
        //                    var ProductFlgResult = _db.Queryable<WarehouseComplete>().Where(t1 => t1.P5 == item.P5)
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
        //            return true;
        //        }
        //        catch (Exception ex)
        //        {
        //            _db.Ado.RollbackTran();
        //            Debug.WriteLine($"数据库操作失败: {ex.Message}");
        //            return false;
        //        }
        //    }
        //}
        #endregion
        public static bool ImportExcelToWaraHouseData(UploadViewModel upload, ISqlSugarClient _db)
        {
            UploadViewModel upload2 = upload;
            List<WarehouseComplete> users = new List<WarehouseComplete>();
            using MemoryStream stream = new MemoryStream();
            upload2.File.CopyTo(stream);
            stream.Position = 0L;
            IWorkbook workbook = null;
            if (Path.GetExtension(upload2.File.FileName).Equals(".xls", StringComparison.OrdinalIgnoreCase))
            {
                workbook = new HSSFWorkbook(stream);
            }
            else if (Path.GetExtension(upload2.File.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                workbook = new XSSFWorkbook(stream, readOnly: false);
            }
            ISheet sheet = workbook.GetSheetAt(0);
            for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
            {
                IRow row = sheet.GetRow(rowIndex);
                if (row != null)
                {
                    DateOnly? date = GetDateOnlyFromCell(row.GetCell(0));
                    float? p2 = ((row.GetCell(10)?.ToString() == "") ? new float?(0f) : new float?(float.Parse(row.GetCell(10)?.ToString())));
                    float? p3 = ((row.GetCell(11)?.ToString() == "") ? new float?(0f) : new float?(float.Parse(row.GetCell(11)?.ToString())));
                    float? p4 = ((row.GetCell(12)?.ToString() == "") ? new float?(0f) : new float?(float.Parse(row.GetCell(12)?.ToString())));
                    float? p5 = ((row.GetCell(13)?.ToString() == "") ? new float?(0f) : new float?(float.Parse(row.GetCell(13)?.ToString())));
                    float? p6 = p2 + p4;
                    float? p7 = ((row.GetCell(15)?.ToString() == "") ? new float?(0f) : new float?(float.Parse(row.GetCell(15)?.ToString())));
                    WarehouseComplete warehouseComplete = new WarehouseComplete
                    {
                        Date = date,
                        P1 = (row.GetCell(1)?.ToString() ?? string.Empty),
                        P2 = (row.GetCell(2)?.ToString() ?? string.Empty),
                        P3 = (row.GetCell(3)?.ToString() ?? string.Empty),
                        P4 = (row.GetCell(4)?.ToString() ?? string.Empty),
                        P5 = (row.GetCell(5)?.ToString() ?? string.Empty),
                        P6 = (row.GetCell(6)?.ToString() ?? string.Empty),
                        P7 = (row.GetCell(7)?.ToString() ?? string.Empty),
                        P8 = (row.GetCell(8)?.ToString() ?? string.Empty),
                        P9 = (row.GetCell(9)?.ToString() ?? string.Empty),
                        P10 = p2,
                        P11 = p3,
                        P12 = p4,
                        P13 = p5,
                        P14 = p6,
                        P15 = p7,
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
                    users.Add(warehouseComplete);
                }
            }
            try
            {
                List<WarehouseComplete> groupedData = (from u in users
                                                       group u by new { u.P4, u.P5 } into g
                                                       select new WarehouseComplete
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
                                                           P10 = g.Sum((WarehouseComplete u) => u.P10),
                                                           P12 = g.Sum((WarehouseComplete u) => u.P12),
                                                           P14 = g.Sum((WarehouseComplete u) => u.P10 + u.P12),
                                                           P15 = g.Sum((WarehouseComplete u) => u.P11 + u.P13),
                                                           CompanyType = upload2?.CompanyType,
                                                           ImportDate = upload2.SelectedMonth,
                                                           Date = (from u in g
                                                                   where u.P10 != 0f || u.P12 != 0f
                                                                   select u.Date).FirstOrDefault()
                                                       }).ToList();
                _db.Ado.BeginTran();
                foreach (WarehouseComplete item in groupedData)
                {
                    WarehouseComplete existing = (from x in _db.Queryable<WarehouseComplete>()
                                                  where x.P4 == item.P4 && x.P5 == item.P5 && x.CompanyType == item.CompanyType && x.ImportDate == item.ImportDate
                                                  select x).First();
                    if (existing != null)
                    {
                        List<TicketResultDto> ProductFlgResult = (from t1 in _db.Queryable<WarehouseComplete>()
                                                                  where t1.P5 == item.P5
                                                                  select t1).LeftJoin((WarehouseComplete t1, DirectoryClass t2) => t1.P5 == t2.specs && t1.P4 == t2.material).LeftJoin((WarehouseComplete t1, DirectoryClass t2, ProductMarking t3) => t2.bigclass == t3.BigClass && t2.smallclass == t3.SubClass).Select((WarehouseComplete t1, DirectoryClass t2, ProductMarking t3) => new TicketResultDto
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
                return true;
            }
            catch (Exception)
            {
                _db.Ado.RollbackTran();
                return false;
            }
        }
    }
}

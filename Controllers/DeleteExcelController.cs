using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace InventoryManagement.Controllers
{
    public class DeleteExcelController : Controller
    {
        private readonly ISqlSugarClient _db;
        public DeleteExcelController(ISqlSugarClient db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DeleteByDate(DeleteViewModel model)
        {
            int rows = _db.Deleteable<Inventory>()
                .Where(it => it.ImportDate == model.ImportDate && it.CompanyType == model.CompanyType)
                .ExecuteCommand();
            if (rows > 0)
            {
                return Ok("数据删除成功！");
            }
            else
            {
                return NotFound("没有数据可以删除！");
            }
        }

        [HttpPost]
        public ActionResult DeleteByTicket(DeleteViewModel model)
        {
            int rows = _db.Deleteable<Ticket>()
                .Where(it => it.ImportDate == model.ImportDate && it.CompanyType == model.CompanyType)
                .ExecuteCommand();
            int rows1 = _db.Deleteable<Ticketcomplete>()
                .Where(it => it.ImportDate == model.ImportDate && it.CompanyType == model.CompanyType)
                .ExecuteCommand();
            if (rows > 0)
            {
                return Ok("数据删除成功！");
            }
            else
            {
                return NotFound("没有数据可以删除！");
            }
        }
        [HttpPost]
        public ActionResult DeleteByWarehouse(DeleteViewModel model)
        {
            int rows = _db.Deleteable<Warehouse>()
                .Where(it => it.ImportDate == model.ImportDate && it.CompanyType == model.CompanyType)
                .ExecuteCommand();
            int rows1 = _db.Deleteable<WarehouseComplete>()
                .Where(it => it.ImportDate == model.ImportDate && it.CompanyType == model.CompanyType)
                .ExecuteCommand();
            if (rows > 0)
            {
                return Ok("数据删除成功！");
            }
            else
            {
                return NotFound("没有数据可以删除！");
            }
        }
        [HttpPost]
        public ActionResult DeleteByDirectoryClass(DeleteViewModel model)
        {
            int rows = _db.Deleteable<DirectoryClass>()
                .ExecuteCommand();
            if (rows > 0)
            {
                return Ok("数据删除成功！");
            }
            else
            {
                return NotFound("没有数据可以删除！");
            }
        }

        [HttpPost]
        public ActionResult DeleteByProductMarkingClass(DeleteViewModel model)
        {
            int rows = _db.Deleteable<ProductMarking>()
                .ExecuteCommand();
            if (rows > 0)
            {
                return Ok("数据删除成功！");
            }
            else
            {
                return NotFound("没有数据可以删除！");
            }
        }
    }
}

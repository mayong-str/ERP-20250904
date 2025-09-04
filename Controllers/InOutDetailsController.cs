using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace InventoryManagement.Controllers
{
    public class InOutDetailsController : Controller
    {
        private readonly ISqlSugarClient _db;
        public InOutDetailsController(ISqlSugarClient db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetAll([FromBody] Inventory user)
        {  
            List<Inventory> inventory = new List<Inventory>();
            if (user.Specs != "" && user.Type == "")
            {
                inventory = _db.Queryable<Inventory>().Where(s => s.Specs == user.Specs && s.Date >= DateOnly.FromDateTime(user.StartDate) && s.Date <= DateOnly.FromDateTime(user.EndDate)).ToList();
                for (int i = 0; i < inventory.Count; i++)
                {
                    if (inventory[i].Type == "成品出库")
                    {
                        inventory[i].Inquantity = inventory[i].Outquantity;
                    }
                }
            }
            else if (user.Specs != "" && user.Type != "")
            {
                if (user.Type == "instoreValue1")
                {
                    inventory = _db.Queryable<Inventory>().Where(s => s.Specs == user.Specs && s.Type == "成品入库" && s.Date >= DateOnly.FromDateTime(user.StartDate) && s.Date <= DateOnly.FromDateTime(user.EndDate)).ToList(); 
                }
                else if (user.Type == "outstoreValue2")
                {
                    inventory = _db.Queryable<Inventory>().Where(s => s.Specs == user.Specs && s.Type == "成品出库" && s.Date >= DateOnly.FromDateTime(user.StartDate) && s.Date <= DateOnly.FromDateTime(user.EndDate)).ToList();
                    for (int i = 0; i < inventory.Count; i++)
                    {
                        if (inventory[i].Type == "成品出库")
                        {
                            inventory[i].Inquantity = inventory[i].Outquantity;
                        }
                    }
                }
            }
            else if (user.Specs != "" && user.Type == "")
            {
                inventory = _db.Queryable<Inventory>().Where(s => s.Specs == user.Specs && s.Date >= DateOnly.FromDateTime(user.StartDate) && s.Date <= DateOnly.FromDateTime(user.EndDate)).ToList();
                for (int i = 0; i < inventory.Count; i++)
                {
                    if (inventory[i].Type == "成品出库")
                    {
                        inventory[i].Inquantity = inventory[i].Outquantity;
                    }
                }
            }
            else if (user.Type == "instoreValue1")
            {
                inventory = _db.Queryable<Inventory>().Where(s => s.Type == "成品入库" && s.Date >= DateOnly.FromDateTime(user.StartDate) && s.Date <= DateOnly.FromDateTime(user.EndDate)).ToList();
            }
            else if (user.Type == "outstoreValue2")
            {
                inventory = _db.Queryable<Inventory>().Where(s => s.Type == "成品出库" && s.Date >= DateOnly.FromDateTime(user.StartDate) && s.Date <= DateOnly.FromDateTime(user.EndDate)).ToList();
                for (int i = 0; i < inventory.Count; i++)
                {
                    if (inventory[i].Type == "成品出库")
                    {
                        inventory[i].Inquantity = inventory[i].Outquantity;
                    }
                }
            }
            else
            {
                inventory = _db.Queryable<Inventory>().Where(s => s.Date >= DateOnly.FromDateTime(user.StartDate) && s.Date <= DateOnly.FromDateTime(user.EndDate)).ToList();
               
                for (int i = 0; i < inventory.Count; i++)
                {
                    if (inventory[i].Type == "成品出库")
                    {
                        inventory[i].Inquantity = inventory[i].Outquantity;
                    }
                }
            }
            return Ok(inventory);
        }

        public IActionResult Result()
        {
            return View();
        }
    }
}

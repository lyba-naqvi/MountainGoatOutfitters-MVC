using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MGO_MVC.Models;

namespace MountainGoatOutfitters.Controllers
{
    public class ItemController : Controller
    {
        private MGOContext context { get; set; }

        public ItemController(MGOContext ctx)
        {
            context = ctx;
        }
        public IActionResult List()
        {
            List<Item> items = context.Items
                .Include(i => i.Category)
                .OrderBy(i => i.Name)
                .ToList();

            return View(items);
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            ViewBag.Categories = context.Categories.OrderBy(c => c.Name).ToList();
            return View("AddEdit", new Item());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            ViewBag.Categories = context.Categories.OrderBy(c => c.Name).ToList();
            var item = context.Items.Find(id);
            return View("AddEdit", item);
        }

        [HttpPost]
        public IActionResult Save(Item item)
        {
            string successMessage;

            if (ModelState.IsValid)
            {
                if (item.ItemId == 0)
                {
                    context.Items.Add(item);
                    successMessage = item.Name + " was added.";
                }
                else
                {
                    context.Items.Update(item);
                    successMessage = item.Name + " was updated.";
                }

                context.SaveChanges();
                TempData["message"] = successMessage;
                return RedirectToAction("List");
            }
            else
            {
                ViewBag.Action = item.ItemId == 0 ? "Add" : "Edit";
                ViewBag.Categories = context.Categories.OrderBy(c => c.Name).ToList();
                return View("AddEdit", item);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var item = context.Items.Find(id);
            return View(item);
        }

        [HttpPost]
        public IActionResult Delete(Item item)
        {
            context.Items.Remove(item);
            context.SaveChanges();
            TempData["message"] = item.Name + " was deleted.";
            return RedirectToAction("List");
        }
    }
}





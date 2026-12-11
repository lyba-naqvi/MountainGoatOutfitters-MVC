using Microsoft.AspNetCore.Mvc;
using MGO_MVC.Models;
using System.Collections.Generic;
using System.Linq;


namespace MGO_MVC.Controllers
{
    public class EmployeeController : Controller
    {
        private MGOContext context { get; set; }

        public EmployeeController(MGOContext ctx)
        {
            context = ctx;
        }

        [Route("[controller]s")]
        public IActionResult List(string selectedPosition)
        {
            // Set ViewBag.SelectedPosition based on the query parameter or default to "Manager"
            ViewBag.SelectedPosition = selectedPosition ?? "All"; // Set default to Manager if no position is selected

            // Get the list of employees based on the selected position
            var employees = context.Employees
                                   .Where(e => string.IsNullOrEmpty(selectedPosition) || e.Position == selectedPosition)
                                   .OrderBy(e => e.LastName)
                                   .ToList();

            ViewBag.Positions = new List<string> { "Manager", "Buyer/Seller", "Seller" };

            return View(employees);
        }

        // New: Filtered Employee List by Position
        [HttpGet]
        public IActionResult FilteredList(string position)
        {
            var employees = string.IsNullOrEmpty(position)
                ? context.Employees.OrderBy(e => e.LastName).ToList()
                : context.Employees.Where(e => e.Position == position).OrderBy(e => e.LastName).ToList();

            ViewBag.Positions = new List<string> { "Manager", "Buyer/Seller", "Seller" };
            ViewBag.SelectedPosition = position;

            return View("List", employees); // Reuse the same List.cshtml view
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            return View("AddEdit", new Employee());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            var employee = context.Employees.Find(id);
            return View("AddEdit", employee);
        }

        [HttpPost]
        public IActionResult Save(Employee employee)
        {
            string successMessage;

            if (ModelState.IsValid)
            {
                if (employee.EmployeeId == 0)
                {
                    context.Employees.Add(employee);
                    successMessage = $"{employee.FirstName} {employee.LastName} was added.";
                }
                else
                {
                    context.Employees.Update(employee);
                    successMessage = $"{employee.FirstName} {employee.LastName} was updated.";
                }

                context.SaveChanges();
                TempData["message"] = successMessage;
                return RedirectToAction("List");
            }
            else
            {
                ViewBag.Action = employee.EmployeeId == 0 ? "Add" : "Edit";
                return View("AddEdit", employee);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = context.Employees.Find(id);
            return View(employee);
        }

        [HttpPost]
        public IActionResult Delete(Employee employee)
        {
            context.Employees.Remove(employee);
            context.SaveChanges();

            TempData["message"] = $"{employee.FirstName} {employee.LastName} was deleted.";
            return RedirectToAction("List");
        }
    }
}





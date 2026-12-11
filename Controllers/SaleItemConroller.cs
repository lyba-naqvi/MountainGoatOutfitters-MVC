using System.Linq;
using MGO_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class SaleItemController : Controller
{
    private MGOContext context;

    public SaleItemController(MGOContext ctx)
    {
        context = ctx;
    }

    public IActionResult List()
    {
        var saleItems = context.SaleItems
            .Include(si => si.Item)
            .Include(si => si.Sale)
            .OrderByDescending(si => si.Sale)
            .ToList();

        return View(saleItems);
    }
}

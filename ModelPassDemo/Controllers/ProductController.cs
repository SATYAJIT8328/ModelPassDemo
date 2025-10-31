using Microsoft.AspNetCore.Mvc;
using ModelPassDemo.Models;
namespace ModelPassDemo.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ShowData(Product prod)
        {
            ViewBag.Id = prod.prodid;
            ViewBag.Name = prod.productname;
            ViewBag.Quantity = prod.prodqty;
            ViewBag.Price = prod.prodprice;
            return View();

        }
    }
}

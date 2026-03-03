using Microsoft.AspNetCore.Mvc;

namespace BaiThucHanhSo3.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "Hello Nguyễn Trọng Phú - 2121050886";
            return View();
        }
    }
}
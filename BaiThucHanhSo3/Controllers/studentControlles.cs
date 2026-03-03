using Microsoft.AspNetCore.Mvc;
using YourProject.Models;

public class StudentController : Controller
{
    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public ActionResult Create(Student student)
    {
        ViewBag.Message = "Đã nhận sinh viên: " 
                          + student.StudentCode + " - " 
                          + student.FullName;
        return View();
    }
}
using DomadiuosHanyfekry_sec.Data;
using DomadiuosHanyfekry_sec.Models;
using Microsoft.AspNetCore.Mvc;

namespace DomadiuosHanyfekry_sec.Controllers
{
    public class StudentController : Controller
    {
        private readonly App_DbContext _context;
        public StudentController(App_DbContext context)
        {
            _context = context;
        }
        public IActionResult Table()
        {
            var x=_context.students.ToList();
            return View(x);
        }
        public IActionResult Add()
        {
  
            return View();
        }
        [HttpPost]
        public IActionResult Add(Student s)
        {
            _context.students.Add(s);
            _context.SaveChanges();

            return RedirectToAction("Table");
        }
        public IActionResult Update(int id)
        {
            var x = _context.students.Find(id);
  
            return View(x);
        }
        [HttpPost]
        public IActionResult Update(Student s)
        {
            _context.students.Update(s);
            _context.SaveChanges();

            return RedirectToAction("Table");
        }
        public IActionResult Delete(int id)
        {
            var x = _context.students.Find(id);

             _context.students.Remove(x);
            _context.SaveChanges();


            return RedirectToAction("Table");
        }


    }
}

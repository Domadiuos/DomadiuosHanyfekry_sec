using DomadiuosHanyfekry_sec.Data;
using DomadiuosHanyfekry_sec.Models;
using Microsoft.AspNetCore.Mvc;

namespace DomadiuosHanyfekry_sec.Controllers
{
    public class CourseController : Controller
    {
        private readonly App_DbContext _context;
        public CourseController(App_DbContext context)
        {
            _context = context;
        }
        public IActionResult Table()
        {
            var x = _context.courses.ToList();
            return View(x);
        }
        public IActionResult Add()
        {

            return View();
        }
        [HttpPost]
        public IActionResult Add(Course s)
        {

            var std = _context.students.Where(l => l.StudentId == s.StudentId).FirstOrDefault();

            if (std != null)
            {
                _context.courses.Add(s);
                _context.SaveChanges();

                return RedirectToAction("Table");
            }
            return View();
               
        }
        public IActionResult Update(int id)
        {
            var x = _context.courses.Find(id);

            return View(x);
        }
        [HttpPost]
        public IActionResult Update(Course s)
        {
            var std = _context.students.Where(l => l.StudentId == s.StudentId).FirstOrDefault();
            if (std != null)
            {
                _context.courses.Update(s);
                _context.SaveChanges();

                return RedirectToAction("Table");
            }
            return View();
        }

        public IActionResult Delete(int id)
        {
            var x = _context.courses.Find(id);

            _context.courses.Remove(x);
            _context.SaveChanges();


            return RedirectToAction("Table");
        }
        public IActionResult View(int? id)
        {
            var x = _context.courses.Where(a => a.StudentId == id).ToList();

            return View(x);
        }
    }
}

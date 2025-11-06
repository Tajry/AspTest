using AspTest.Data;
using AspTest.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspTest.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDBcontext _data;

        public StudentController (ApplicationDBcontext db)
        {
            _data = db;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Detail()  
        {

            IEnumerable<Students> allSt = _data.Student;


            return View(allSt);
        }
       
        
        public IActionResult Creat()
        {
            return View();
        }

        

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            Students st = _data.Student.Find(id);



            return View(st);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int? id , Students st)
        {
            if (id != st.id) return NotFound();
            _data.Update(st);
            _data.SaveChanges();

            return RedirectToAction("Detail");
        }




        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Creat(Students bj)           
        {
            try
            {
                _data.Student.Add(bj);
                _data.SaveChanges();
                return RedirectToAction("Detail");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message);
                throw;
            }

        }

        public IActionResult Delete(int id)
        {
            if (id == null) return NotFound();
            
            Students st = _data.Student.Find(id);
            
            if (st == null) return NotFound();

            _data.Remove(st);
            _data.SaveChanges();

            return RedirectToAction("Detail");
        }

    }
}

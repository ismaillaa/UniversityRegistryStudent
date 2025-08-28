using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniversityStudentManagement.Data;
using UniversityStudentManagement.Models;

namespace StudentRegistry.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly AppDbContext _db;

        public StudentController(AppDbContext db) {
            _db = db;
        }

        public IActionResult Index(string searchString)
        {
            var students = from s in _db.UniversityStudents
                           select s;

            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.FullName.Contains(searchString) || s.Email.Contains(searchString));
            }

            return View(students.ToList());
        }



        //GET
        public IActionResult Create()
        {
                    
            return View();
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(UniversityStudent obj)
        {
            
            if (ModelState.IsValid)
            {
                _db.UniversityStudents.Add(obj);
                _db.SaveChanges();
                TempData["success"] = "Student created successfully";
                return RedirectToAction("Index");
            }

            return View(obj);
        }


        //GET
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var StudentFromDb = _db.UniversityStudents.Find(id);
            if (StudentFromDb == null)
            {
                return NotFound();
            }

            return View(StudentFromDb);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UniversityStudent obj)
        {
            if (ModelState.IsValid)
            {
                _db.UniversityStudents.Update(obj);
                _db.SaveChanges();
                TempData["success"] = "Student updated successfully";
                return RedirectToAction("Index");
            }

            return View(obj);
        }

        //GET
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var StudentFromDb = _db.UniversityStudents.Find(id);
            if (StudentFromDb == null)
            {
                return NotFound();
            }

            return View(StudentFromDb);
        }

        //POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePost(int? id)
        {
            
            
                var obj = _db.UniversityStudents.Find(id);
                if (obj == null)
                {
                    return NotFound();
                }


                _db.UniversityStudents.Remove(obj);
                _db.SaveChanges();
                TempData["success"] = "Student removed successfully";
                return RedirectToAction("Index");
            
        }

    }
}

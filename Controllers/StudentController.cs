using StudentManagementSystem.Models;
using System.Web.Mvc;

namespace StudentManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        // Create one instance of our repository to use in all actions
        private StudentRepository repo = new StudentRepository();

        // ─────────────────────────────────────────
        // INDEX — Show all students
        // URL: /Student/Index  or just /Student
        // ─────────────────────────────────────────
        public ActionResult Index()
        {
            var students = repo.GetAllStudents();
            return View(students); // Pass list to the View
        }

        // ─────────────────────────────────────────
        // CREATE (GET) — Show the empty form
        // URL: /Student/Create
        // ─────────────────────────────────────────
        public ActionResult Create()
        {
            return View();
        }

        // CREATE (POST) — Handle form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Student student)
        {
            if (ModelState.IsValid) // Check if all validations passed
            {
                repo.AddStudent(student);
                TempData["Message"] = "Student added successfully!";
                return RedirectToAction("Index"); // Go back to list
            }
            return View(student); // If invalid, show form again with errors
        }

        // ─────────────────────────────────────────
        // EDIT (GET) — Show form with existing data
        // URL: /Student/Edit/5
        // ─────────────────────────────────────────
        public ActionResult Edit(int id)
        {
            var student = repo.GetStudentById(id);
            if (student == null) return HttpNotFound();
            return View(student);
        }

        // EDIT (POST) — Save the updated data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                repo.UpdateStudent(student);
                TempData["Message"] = "Student updated successfully!";
                return RedirectToAction("Index");
            }
            return View(student);
        }

        // ─────────────────────────────────────────
        // DELETE (GET) — Show confirmation page
        // URL: /Student/Delete/5
        // ─────────────────────────────────────────
        public ActionResult Delete(int id)
        {
            var student = repo.GetStudentById(id);
            if (student == null) return HttpNotFound();
            return View(student);
        }

        // DELETE (POST) — Actually delete the student
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            repo.DeleteStudent(id);
            TempData["Message"] = "Student deleted successfully!";
            return RedirectToAction("Index");
        }

        // ─────────────────────────────────────────
        // DETAILS — View one student's full info
        // URL: /Student/Details/5
        // ─────────────────────────────────────────
        public ActionResult Details(int id)
        {
            var student = repo.GetStudentById(id);
            if (student == null) return HttpNotFound();
            return View(student);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Student_crud.Data;
using Student_crud.Models;

namespace Student_crud.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _db;

        public StudentsController(AppDbContext db)
        {
            _db = db;
            if (_db == null)
                throw new Exception("DB CONTEXT IS NULL !!!!");
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var std = await _db.Students.ToListAsync();
            return Json(std);
            
        }

        [HttpGet]
        public async Task<IActionResult> Get(int? id)
        {
            var std = await _db.Students.FindAsync(id);
            return std is null ? NotFound() : Json(std);
        }


        [HttpPost]
        public async Task<IActionResult> Create(Student std)
        {
            _db.Students.Add(std);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Student Added Successfully" });
        }

        [HttpPost]
        public async Task<IActionResult> Update(Student std)
        {
            _db.Students.Update(std);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Student Updated Successfully" });
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int? id)
        {
            var std = await _db.Students.FindAsync(id);
            if (std == null) 
                return NotFound();

            _db.Students.Remove(std);
            await _db.SaveChangesAsync();

            return Json(std);
        }
    }

}

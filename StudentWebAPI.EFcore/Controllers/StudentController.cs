using DBAccess.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DBAccess.Models;

namespace StudentWebAPI.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        
        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            
            var lst = await _context.TblStudents
                .AsNoTracking()
                .Where(x => x.DeleteFlag == false)
                .ToListAsync();

            return Ok(lst);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var item = await _context.TblStudents
                .FirstOrDefaultAsync(x => x.StudentId == id && x.DeleteFlag == false);

            if (item is null)
            {
                return NotFound("No Student Found.");
            }
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent(TblStudent student)
        {
            
            student.DeleteFlag = false;

            await _context.TblStudents.AddAsync(student);
            var result = await _context.SaveChangesAsync();

            return Ok(result > 0 ? "Saving Successful." : "Saving Failed.");
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, TblStudent student)
        {
            var item = await _context.TblStudents
                .FirstOrDefaultAsync(x => x.StudentId == id && x.DeleteFlag == false);

            if (item is null)
            {
                return NotFound("No Student Found.");
            }

          
            item.StudentCode = student.StudentCode;
            item.FirstName = student.FirstName;
            item.LastName = student.LastName;
            item.DateOfBirth = student.DateOfBirth;

            var result = await _context.SaveChangesAsync();
            return Ok(result > 0 ? "Updating Successful." : "Updating Failed.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var item = await _context.TblStudents
                .FirstOrDefaultAsync(x => x.StudentId == id && x.DeleteFlag == false);

            if (item is null)
            {
                return NotFound("No Student Found.");
            }

          
            item.DeleteFlag = true;

            var result = await _context.SaveChangesAsync();
            return Ok(result > 0 ? "Deleting Successful." : "Deleting Failed.");
        }
    }
}
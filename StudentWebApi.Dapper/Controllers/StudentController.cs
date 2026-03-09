using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using StudentWebAPI.Dapper.Models;

namespace StudentWebApi.Dapper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : Controller
    {
        private readonly IConfiguration Config;

        public StudentController(IConfiguration configuration)
        {
            Config = configuration;
        }
        [HttpGet]
        public IActionResult Read()
        {
            using (IDbConnection connection = new SqlConnection(Config.GetConnectionString("DbConnection")))
            {
                var students = connection.Query<StudentModel>("SELECT * FROM Tbl_Student WHERE DeleteFlag = 0;");
                return Ok(students);
            }
        }
        [HttpGet("{id}")]
        public IActionResult ReadById(int id)
        {
            using (IDbConnection connection = new SqlConnection(Config.GetConnectionString("DbConnection")))
            {
                var student = connection.QueryFirstOrDefault<StudentModel>("SELECT * FROM Tbl_Student WHERE StudentId = @Id AND DeleteFlag = 0;", new
                {
                    Id = id
                });
                if (student == null)
                {
                    return NotFound();
                }
                return Ok(student);
            }
        }
        [HttpPost]
        public IActionResult AddStudent(StudentRequestModel student)
        {
            string query = @"INSERT INTO Tbl_Student (StudentCode, FirstName, LastName, DateOfBirth, DeleteFlag) 
                                 VALUES (@StudentCode, @FirstName, @LastName, @DateOfBirth, 0)";
            using (IDbConnection connection = new SqlConnection(Config.GetConnectionString("DbConnection")))
            {
                int rowsAffected = connection.Execute(query, student);
                return Ok(rowsAffected > 0 ? "Saved" : "Failed to Saved");
            }
        }
        [HttpPatch("{id}")]
        public IActionResult UpdateStudent(int id, StudentRequestModel student)
        {
            string query = "UPDATE Tbl_Student SET " +
                "StudentCode = @StudentCode, " +
                "FirstName = @FirstName, " +
                "LastName = @LastName, " +
                "DateOfBirth = @DateOfBirth " +
                "WHERE StudentId = @Id AND DeleteFlag = 0";
            using (IDbConnection connection = new SqlConnection(Config.GetConnectionString("DbConnection")))
            {
                int result = connection.Execute(query, new
                {
                    StudentId = id,
                    student.StudentCode,
                    student.FirstName,
                    student.LastName,
                    student.DateOfBirth

                });
                if (result > 0)
                {
                    return Ok("Updated");
                }
                else
                {
                    return NotFound("Student not found or failed to update.");
                }



            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            string query = "UPDATE Tbl_Student SET DeleteFlag = 1 WHERE StudentId = @Id AND DeleteFlag = 0";
            using (IDbConnection connection = new SqlConnection(Config.GetConnectionString("DbConnection")))
            {
                int result = connection.Execute(query, new { StudentId = id });
                if (result > 0)
                {
                    return Ok("Deleted");
                }
                else
                {
                    return NotFound("Student not found or failed to delete.");
                }
            }
        }
    }
}

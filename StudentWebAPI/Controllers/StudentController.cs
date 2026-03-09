using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentWebAPI.Models;
using System.Data;

namespace APHWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public StudentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();


                string query = "SELECT * FROM Tbl_Student WHERE DeleteFlag = 0;";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = command.ExecuteReader();
                    List<StudentModel> students = new List<StudentModel>();

                    while (reader.Read())
                    {
                        StudentModel student = new StudentModel
                        {
                            StudentId = Convert.ToInt32(reader["StudentId"]),
                            StudentCode = Convert.ToString(reader["StudentCode"]),
                            FirstName = Convert.ToString(reader["FirstName"]),
                            LastName = Convert.ToString(reader["LastName"]),
                            DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                            DeleteFlag = Convert.ToBoolean(reader["DeleteFlag"])
                        };
                        students.Add(student);
                    }

                    connection.Close();
                    return Ok(students);
                }
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Tbl_Student WHERE StudentId = @StudentId AND DeleteFlag = 0;";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", id);
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        StudentModel student = new StudentModel
                        {
                            StudentId = Convert.ToInt32(reader["StudentId"]),
                            StudentCode = Convert.ToString(reader["StudentCode"]),
                            FirstName = Convert.ToString(reader["FirstName"]),
                            LastName = Convert.ToString(reader["LastName"]),
                            DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                            DeleteFlag = Convert.ToBoolean(reader["DeleteFlag"])
                        };
                        connection.Close();
                        return Ok(student);
                    }
                    else
                    {
                        connection.Close();
                        return NotFound("Student not found.");
                    }
                }
            }
        }

        [HttpPost]
        public IActionResult CreateStudent(StudentRequestModel requestModel)
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO Tbl_Student (StudentCode, FirstName, LastName, DateOfBirth, DeleteFlag) 
                                 VALUES (@StudentCode, @FirstName, @LastName, @DateOfBirth, 0)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentCode", requestModel.StudentCode);
                    command.Parameters.AddWithValue("@FirstName", requestModel.FirstName);
                    command.Parameters.AddWithValue("@LastName", requestModel.LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", requestModel.DateOfBirth);

                    int result = command.ExecuteNonQuery();
                    connection.Close();

                    return Ok(result > 0 ? "Student Registered Successfully." : "Registration Failed.");
                }
            }
        }

        [HttpPatch("{id}")]
        public IActionResult UpdateStudent(int id, StudentRequestModel requestModel)
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"UPDATE Tbl_Student 
                                 SET StudentCode = @StudentCode, 
                                     FirstName = @FirstName, 
                                     LastName = @LastName, 
                                     DateOfBirth = @DateOfBirth 
                                 WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", id);
                    command.Parameters.AddWithValue("@StudentCode", requestModel.StudentCode);
                    command.Parameters.AddWithValue("@FirstName", requestModel.FirstName);
                    command.Parameters.AddWithValue("@LastName", requestModel.LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", requestModel.DateOfBirth);

                    int result = command.ExecuteNonQuery();
                    connection.Close();

                    return Ok(result > 0 ? "Student Update Successful." : "Update Failed.");
                }
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();


                string query = "UPDATE Tbl_Student SET DeleteFlag = 1 WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", id);

                    int result = command.ExecuteNonQuery();
                    connection.Close();

                    return Ok(result > 0 ? "Student Records Deleted." : "Delete Failed.");
                }
            }
        }
    }
}
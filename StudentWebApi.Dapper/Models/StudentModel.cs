namespace StudentWebAPI.Dapper.Models
{
    public class StudentModel
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public bool DeleteFlag { get; set; }
    }
}

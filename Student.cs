namespace StudentManager.Api
{
    public class Student
    {
        public int Id { get; set; } // Khóa chính
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}

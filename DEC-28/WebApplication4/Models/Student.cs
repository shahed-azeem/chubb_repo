namespace WebApplication6.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int PhoneNumber{get;set;}
        public int? CourseId{get;set;}

        public Course? Course {get;set;}
    }
}
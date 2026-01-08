namespace WebApplication15.Model
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public virtual ICollection<StudentCourse>? StudentCourses { get; set; }
    }
}
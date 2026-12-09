namespace UMS.BLL.Dto
{
    public class RegistrationResponseDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";

        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";

        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = "";
    }
}
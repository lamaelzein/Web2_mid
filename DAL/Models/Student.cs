

namespace UMS.DAL.Models
{
    public class Student : BaseEntity
    {
        public string Fname { get; set; } = "";
        public string Lname { get; set; } = "";

        public List<Registration> Registrations
        { get; set; } = new();
        public string Name { get; set; }
    }
}


namespace UMS.DAL.Models
{
    public class Course : BaseEntity
    {
        public string Name { get; set; } = "";

        public List<Registration> Registrations
        { get; set; } = new();
    }
}
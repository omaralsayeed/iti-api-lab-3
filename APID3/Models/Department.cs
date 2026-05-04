
namespace APID3.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string PhoneNumber { get; set; }
        public string Hanger { get; set; }
        public int? ManagerId { get; set; }
        public Student Manager { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
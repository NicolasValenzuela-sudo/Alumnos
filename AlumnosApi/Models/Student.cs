using System.ComponentModel.DataAnnotations;

namespace AlumnosApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        [Range(1,int.MaxValue)]
        public int Age { get; set; }   = int.MinValue;
        public string dni { get; set; } = string.Empty;
    }
}


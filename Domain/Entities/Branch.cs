using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Branch : BaseEntity
    {
        public string Name { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        
        // Navigation properties
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
    }
}

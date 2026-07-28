using System;
using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class Student : BaseEntity
    {
        public string Name { get; set; }
        
        public string? TcKimlikNo { get; set; }
        public string? Gender { get; set; }
        
        public Guid? BranchId { get; set; }
        public Branch? Branch { get; set; }
        
        public LanguageLevel? Level { get; set; }

        public Guid? ClassroomId { get; set; }
        public Classroom? Classroom { get; set; }
        public string? StudentNumber { get; set; }

        public ICollection<StudentParent> StudentParents { get; set; } = new List<StudentParent>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}



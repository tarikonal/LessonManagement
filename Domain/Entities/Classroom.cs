using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Classroom : BaseEntity
    {
        public string Name { get; set; }
        public Guid? BranchId { get; set; }
        public Branch? Branch { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}

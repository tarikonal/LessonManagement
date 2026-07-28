using System;
using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class Lesson : BaseEntity
    {
        public string Name { get; set; }
        public Guid? BranchId { get; set; }
        public Branch? Branch { get; set; }
        public LanguageLevel? Level { get; set; }
        public decimal Price { get; set; } = 0;
    }
}


using System;
using Domain.Enums;

namespace Domain.Entities
{
    public class StudentParent : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Student Student { get; set; }

        public Guid ParentId { get; set; }
        public Parent Parent { get; set; }

        public RelationshipType RelationshipType { get; set; }
        public bool IsPrimaryContact { get; set; } = false;
        public bool IsFinancialResponsible { get; set; } = false;
    }
}

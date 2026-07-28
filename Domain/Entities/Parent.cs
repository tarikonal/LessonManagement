using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Parent : BaseEntity
    {
        public string Name { get; set; }
        public string? TcKimlikNo { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? Occupation { get; set; }
        
        // Optional link to application user (for parent portal access)
        public string? PortalUserId { get; set; }

        // Navigation properties
        public ICollection<StudentParent> StudentParents { get; set; } = new List<StudentParent>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}

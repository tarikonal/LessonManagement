using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class AcademicPeriod : BaseEntity
    {
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}

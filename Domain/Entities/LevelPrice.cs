using System;
using Domain.Enums;

namespace Domain.Entities
{
    public class LevelPrice : BaseEntity
    {
        public LanguageLevel Level { get; set; }
        public decimal Price { get; set; }
    }
}

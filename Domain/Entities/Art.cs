using Domain.Enumerators;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Art : BaseEntity
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required string Author { get; set; }
        public required DateTime Year { get; set; }
        public ArtStatus Status { get; set; }
        public decimal Price { get; set; }
        public string? Style { get; set; } 
        public string? Period { get; set; } 
    }
}

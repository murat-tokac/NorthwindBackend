using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities.Concrete
{
    public class Product:IEntity
    {
        public int ProductID { get; set; }
        [Required, StringLength(40)]
        public string ProductName { get; set; }
        public int? CategoryId { get; set; }
        [StringLength(20)]
        public string? QuantityPerUnit { get; set; }
        [Range(0, 1_000_000)]
        public decimal? UnitPrice { get; set; }
        [Range(0, short.MaxValue)]
        public short? UnitsInStock { get; set; }
    }
}

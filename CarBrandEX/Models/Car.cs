using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarBrandEX.Models
{
    [Table("CarTbl")]
    public class Car
    {
        [Key]
        public Int64 CarID {  get; set; }
        public string CarName { get; set; }
        public string CarDesc { get; set; }
        public decimal Price {  get; set; }
        public Int64 BrandID {  get; set; } 
        public virtual Brand Brand { get; set; }
        public virtual List<CarOwner> CarOwners { get; set; }   
    }
}

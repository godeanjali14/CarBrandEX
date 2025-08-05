using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarBrandEX.Models
{
    [Table("CityTbl")]
    public class City
    {
        [Key]
        public Int64 CityID {  get; set; } 
        public string CityName { get; set; }    
        public virtual List<CarOwner>CarOwners { get; set; }    
    }
}

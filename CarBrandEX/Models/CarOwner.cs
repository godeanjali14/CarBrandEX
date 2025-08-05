using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarBrandEX.Models
{
    [Table("CarOwnerTbl")]
    public class CarOwner
    {
        [Key]
        public Int64 CarOwnerID {  get; set; }
        public string CarOwnerName { get; set; }
        public Int64 CarID {  get; set; } 
        public virtual Car Car { get; set; }    
        public Int64 CityID {  get; set; }
        public virtual City City { get; set; }  
    }
}

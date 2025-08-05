using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarBrandEX.Models
{
    [Table("BrandTbl")]
    public class Brand
    {
        [Key]
        public Int64 BrandID {  get; set; }
        public string BrandName {  get; set; }
        public virtual List<Car> Cars { get; set; }  
    }
}

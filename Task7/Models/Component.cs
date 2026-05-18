using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Task7.Models
{
    public class Component
    {
        [Key]
        [MaxLength(10)]
        public string Code { get; set; } 
        
        [MaxLength(300)]
        public string Name { get; set; } 
        
        public string Description { get; set; } 
        
        public int ComponentManufacturersId { get; set; } 
        public int ComponentTypesId { get; set; } 

        public ComponentManufacturer ComponentManufacturer { get; set; }
        public ComponentType ComponentType { get; set; }
        public ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
    }
}
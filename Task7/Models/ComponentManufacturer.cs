using System.ComponentModel.DataAnnotations;

namespace Task7.Models
{
    public class ComponentManufacturer
    {
        public int Id { get; set; } 
        
        [MaxLength(30)]
        public string Abbreviation { get; set; } 
        
        [MaxLength(300)]
        public string FullName { get; set; } 
        
        public DateTime FoundationDate { get; set; } 

        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}
using System.ComponentModel.DataAnnotations;

namespace Task7.Models
{
    public class ComponentType
    {
        public int Id { get; set; } 
        
        [MaxLength(30)]
        public string Abbreviation { get; set; } 
        
        [MaxLength(150)]
        public string Name { get; set; } 

        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}
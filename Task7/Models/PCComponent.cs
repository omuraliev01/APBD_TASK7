using System.ComponentModel.DataAnnotations;

namespace Task7.Models
{
    public class PCComponent
    {
        public int PCId { get; set; } 
        
        [MaxLength(10)]
        public string ComponentCode { get; set; } 
        
        public int Amount { get; set; } 

        public PC PC { get; set; }
        public Component Component { get; set; }
    }
}
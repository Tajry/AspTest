using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AspTest.Models
{
    public class Students
    {
        [Key]
        public int id { get; set; }
        
        [Required]
        
        [DisplayName("ชื่อนักเรียน")]
        public string name  { get; set; }
        
        [DisplayName("อายุ")]

        public int age { get; set; }
        
        [DisplayName("เพศ")] 
        public string gender { get; set; }
        
        [DisplayName("ชั้น")]

        public string classroom { get; set; }
        
        [DisplayName("คะแนนสอบ")]

        public float score { get; set; }
        
    }
}

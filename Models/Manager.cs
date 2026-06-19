using System.ComponentModel.DataAnnotations;

namespace api_microservices_manager.Models
{
    public class Manager
    {
        [Key]
        public int mid { get; set; }
        public string mname { get; set; }
    }
}

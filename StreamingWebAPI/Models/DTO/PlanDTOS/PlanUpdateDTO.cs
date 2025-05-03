using StreamingWebAPI.Constants;
using System.ComponentModel.DataAnnotations;

namespace StreamingWebAPI.Models.DTO.PlanDTOS
{
    public class PlanUpdateDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public PlanType Name { get; set; }
        public string? Description { get; set; }
        [Required]
        public double Price { get; set; }
        [Required]
        public int Duration { get; set; }
        [Required]
        public string Resolution { get; set; }
        public double Discount { get; set; } = 0;
        
    }
}

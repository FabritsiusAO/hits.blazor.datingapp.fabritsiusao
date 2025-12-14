using System.ComponentModel.DataAnnotations;

namespace hits.blazor.datingapp.fabritsiusao.Models
{
    public class Interest
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;
    }
}
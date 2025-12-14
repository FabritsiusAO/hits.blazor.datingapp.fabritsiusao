using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hits.blazor.datingapp.fabritsiusao.Models
{
    public class Profile
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [Range(18, 100, ErrorMessage = "Возраст от 18 до 100 лет")]
        public int Age { get; set; }
        
        [Required]
        public string Gender { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Bio { get; set; } = string.Empty;
        
        public string City { get; set; } = string.Empty;
        
        public List<Interest> Interests { get; set; } = new();
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public string PhotoUrl { get; set; } = "/images/default-avatar.png";
        
        [Column(TypeName = "TEXT")]
        public string PhotoBase64 { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
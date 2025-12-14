using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hits.blazor.datingapp.fabritsiusao.Models
{
    public class Message
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        public Guid SenderId { get; set; }
        
        [Required]
        public Guid ReceiverId { get; set; }
        
        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;
        
        public DateTime SentAt { get; set; } = DateTime.Now;
        
        public bool IsRead { get; set; } = false;
        
        // Навигационные свойства (не будут маппиться в БД)
        [NotMapped]
        public Profile? Sender { get; set; }
        
        [NotMapped]
        public Profile? Receiver { get; set; }
    }
}
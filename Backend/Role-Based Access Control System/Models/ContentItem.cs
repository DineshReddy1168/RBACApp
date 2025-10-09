using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Role_Based_Access_Control_System.Models
{
    public class ContentItem
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(256)]
        public string Title { get; set; }
        [Required]
        public string Body { get; set; }
        [Required]
       // [BindNever]
        public string CreatedBy { get; set; } = string.Empty;
        [Required]
      //  [BindNever]
        public DateTime CreatedAt { get; set; }
    }
}

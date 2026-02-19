using System;
using System.ComponentModel.DataAnnotations;

namespace UniBazaarLite.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Title { get; set; }

        [Required, StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required, StringLength(100)]
        public string? Location { get; set; }

        public int Capacity { get; set; }

        // Ek alanlar eklenebilir (ör: kayıtlı kullanıcılar vs.)
    }
}
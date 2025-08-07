using System;
using System.ComponentModel.DataAnnotations;

namespace QLBaiViet.Models
{

    public class Article
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        public string Summary { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string Topic { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Pending";

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
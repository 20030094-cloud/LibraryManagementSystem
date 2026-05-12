using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(100)]
        public string Author { get; set; }

        public string Genre { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        public string ISBN { get; set; }

        public string Summary { get; set; }

        public string CoverImage { get; set; }

        public bool IsAvailable { get; set; } = true;

        public virtual ICollection<BorrowRecord> BorrowRecords { get; set; }
        public virtual ICollection<Feedback> Feedbacks { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Dashboard.Model
{
    public class Borrow
    {
        public int Id { get; set; }   

        [Required(ErrorMessage = "Borrower name is required.")]
        [StringLength(100)]
        public string BorrowerName { get; set; } = null!;

        [Required(ErrorMessage = "Contact number is required.")]
        [StringLength(20)]
        [RegularExpression(@"^\+?[0-9]+$", ErrorMessage = "Invalid contact number.")]
        public string ContactNo { get; set; } = null!;

        [Required(ErrorMessage = "Return date is required.")]
        [DataType(DataType.Date)]
        public DateTime ReturnDate { get; set; }

        [Required(ErrorMessage = "Purpose is required.")]
        [StringLength(255)]
        public string Purpose { get; set; } = null!;

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(150)]
        public string LocationOfUse { get; set; } = null!;

        public bool isReturned { get; set; } = false;
        public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    }
}

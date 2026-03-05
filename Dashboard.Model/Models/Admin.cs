using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Dashboard.Model
{
    public class Admin
    {   
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Username must be provided.")]
        [Column(TypeName = "VARCHAR(50)")]
        [StringLength(50)]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "First name must be provided.")]
        [Column(TypeName = "VARCHAR(50)")]
        [StringLength(50)]
        public string Firstname { get; set; } = null!;

        [Required(ErrorMessage = "Last name must be provided.")]
        [Column(TypeName = "VARCHAR(50)")]
        [StringLength(50)]
        public string Lastname { get; set; } = null!;

        [Required(ErrorMessage = "Email must be provided.")]
        [Column(TypeName = "VARCHAR(100)")]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password must be provided.")]
        [Column(TypeName = "VARCHAR(100)")]
        public string PasswordHash { get; set; } = null!;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Apartment_Management_System.Models
{
    public class Resident
    {
        [Key]
        [StringLength(4)]
        public required string Flat_Number { get; set; }
        [Required]
        [StringLength(7)]
        public required string Resident_Type { get; set; }
        [Required]
        [StringLength(50)]
        public required string Owner_Name { get; set; }
        [Required]
        public DateOnly Regn_Date { get; set; }
        [Required]
        [StringLength(12)]
        public required string Flat_Type { get; set; }
        [Required]
        public int Sqft { get; set; }
        [Required]
        [StringLength(100)]
        public string Alt_Address { get; set; }
        [Required]
        [StringLength(12)]
        public string Mobile_Number { get; set; }
        [Required]
        [StringLength(100)]
        public string Email { get; set; }
        [Required]
        public DateOnly First_Payment { get; set; }
        [Required]
        public string Remarks { get; set; }
        

    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticApteka.Models
{
    [Table("Receipts")]
    public class Receipt
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string ReceiptNumber { get; set; } = string.Empty;

        [Required]
        [ForeignKey("Pharmacist")]
        public int PharmacistId { get; set; }

        [Required]
        public DateTime SaleDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal TotalSum { get; set; }

        public virtual Pharmacist Pharmacist { get; set; } = null!;
        public virtual ICollection<ReceiptDetail> ReceiptDetails { get; set; } = new List<ReceiptDetail>();
    }
}

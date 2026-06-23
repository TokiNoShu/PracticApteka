using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PracticApteka.Models
{
    [Table("ReceiptDetails")]
    public class ReceiptDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Receipt")]
        public int ReceiptId { get; set; }

        [Required]
        [ForeignKey("Medication")]
        public int MedicationId { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PriceAtSale { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Subtotal { get; set; }

        public virtual Receipt Receipt { get; set; } = null!;
        public virtual Medication Medication { get; set; } = null!;
    }
}

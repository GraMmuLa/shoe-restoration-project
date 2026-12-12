using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeRestorationProject.Domain.Models;

[Table("ShoeImages")]
public class ShoeImage
{
    [Key]
    [Column("Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    [Column("Name", TypeName = "nvarchar(255)")]
    public string Name { get; set; } = null!;

    [Column("ImageData", TypeName = "varbinary(max)")]
    public byte[]? ImageData { get; set; }

    [Column("ShoeId", TypeName = "int")]
    public int ShoeId { get; set; }

    [ForeignKey("ShoeId")]
    public Shoe Shoe { get; set; } = null!;
}

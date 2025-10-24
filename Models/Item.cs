using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LostFound.API.Models;

[Table("items")]
public partial class Item
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("title")]
    [StringLength(100)]
    public string Title { get; set; } = null!;
    [Column("datelost", TypeName = "date")]
    public DateOnly Datelost { get; set; }
    [Column("adresslost")]
    [StringLength(100)]
    public string Adresslost { get; set; } = null!;
    [Column("imageurl")]
    [StringLength(100)]
    public string? Imageurl { get; set; }
    [Column("description")]
    public string? Description { get; set; }
    [Column("status")]
    [StringLength(100)]
    public string? Status { get; set; }
    [Column("created_at", TypeName = "date")]
    public DateOnly CreatedAt { get; set; }
    [Column("userid")]
    public int Userid { get; set; }
    [ForeignKey("Userid")]
    [InverseProperty("Items")]
    public virtual User User { get; set; } = null!;
}

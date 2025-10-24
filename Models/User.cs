using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LostFound.API.Models;

[Table("users")]
public partial class User
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column("phonenumber")]
    [StringLength(13)]
    public string Phonenumber { get; set; } = null!;

    [Column("created_at", TypeName = "date")]
    public DateOnly CreatedAt { get; set; }
    [Column("isverified")]
    public bool? Isverified { get; set; }
    [Column("email")]
    public string? Email { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}

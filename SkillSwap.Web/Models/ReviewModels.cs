using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Web.Models;

public sealed class ReviewFormViewModel
{
    public int BookingId { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [StringLength(500)]
    public string Comment { get; set; } = "";
}
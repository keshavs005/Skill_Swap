using System.ComponentModel.DataAnnotations;

namespace SkillSwap.Web.Models;

public sealed record SkillCard(int Id, string Title, string Description, string TeacherName, string CategoryName);
public sealed record SkillDetailsViewModel(int Id, string Title, string Description, int TeacherId, string TeacherName, string CategoryName);
public sealed record CategoryOption(int Id, string Name, string Description);

public sealed class CreateListingViewModel
{
    public int CategoryId { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = "";

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = "";

    public IReadOnlyList<CategoryOption> Categories { get; set; } = [];
}

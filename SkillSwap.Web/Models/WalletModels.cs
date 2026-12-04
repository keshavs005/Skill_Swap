using System.Text.Json;

namespace SkillSwap.Web.Models;

public sealed class WalletDto
{
    public int Id { get; set; }
    public int UserProfileId { get; set; }
    public decimal AvailableCredits { get; set; }
    public decimal ReservedCredits { get; set; }
}

public sealed class CreditTransactionDto
{
    public int Id { get; set; }
    public int? BookingId { get; set; }
    public int? FromWalletId { get; set; }
    public int? ToWalletId { get; set; }
    public decimal Amount { get; set; }
    public JsonElement TransactionType { get; set; }
    public DateTime CreatedAt { get; set; }

    public string TypeName => TransactionType.ValueKind == JsonValueKind.String
        ? TransactionType.GetString() ?? ""
        : TransactionType.ToString();
}

public sealed class WalletViewModel
{
    public required WalletDto Wallet { get; init; }
    public required IReadOnlyList<CreditTransactionDto> Transactions { get; init; }
}
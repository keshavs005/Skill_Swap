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

    public string TypeName => TransactionType.ValueKind switch
    {
        JsonValueKind.String => TransactionType.GetString() ?? "",
        JsonValueKind.Number => TransactionType.GetInt32() switch
        {
            0 => "InitialGrant",
            1 => "Reservation",
            2 => "Release",
            3 => "CompletedTransfer",
            var other => other.ToString()
        },
        _ => ""
    };

    public (string Label, string AmountText, string Css) DescribeFor(int walletId)
    {
        var amount = Amount.ToString("0.##");
        return TypeName switch
        {
            "InitialGrant" => ("Welcome credits", $"+{amount}", "text-success"),
            "Reservation" => ("Held for a booking", $"{amount} held", "text-muted"),
            "Release" => ("Hold released", $"{amount} returned", "text-muted"),
            "CompletedTransfer" when ToWalletId == walletId && FromWalletId != walletId => ("Earned from a session", $"+{amount}", "text-success"),
            "CompletedTransfer" => ("Paid for a session", $"−{amount}", "text-danger"),
            _ => (TypeName, amount, "")
        };
    }
}

public sealed class WalletViewModel
{
    public required WalletDto Wallet { get; init; }
    public required IReadOnlyList<CreditTransactionDto> Transactions { get; init; }
}
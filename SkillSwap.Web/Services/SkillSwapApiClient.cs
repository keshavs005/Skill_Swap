using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using SkillSwap.Web.Models;

namespace SkillSwap.Web.Services;

public sealed record ApiResult(bool Success, string? Error)
{
    public static ApiResult Ok() => new(true, null);
    public static ApiResult Fail(string error) => new(false, error);
}

public sealed class SkillSwapApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<SkillCard>> GetSkillsAsync(
        string? search = null,
        CancellationToken ct = default)
    {
        var requestUri = "api/skills" +
            (string.IsNullOrWhiteSpace(search)
                ? ""
                : $"?search={Uri.EscapeDataString(search)}");

        try
        {
            return await httpClient.GetFromJsonAsync<List<SkillCard>>(requestUri, ct) ?? [];
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            return [];
        }
    }

    public async Task<SkillDetailsViewModel?> GetSkillAsync(
        int id,
        CancellationToken ct = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<SkillDetailsViewModel>($"api/skills/{id}", ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<CategoryOption>> GetCategoriesAsync(CancellationToken ct = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<List<CategoryOption>>("api/categories", ct) ?? [];
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    public Task<ApiResult> CreateListingAsync(
        int teacherId,
        int categoryId,
        string title,
        string description,
        CancellationToken ct = default) =>
        PostAsync("api/skills", new { TeacherId = teacherId, CategoryId = categoryId, Title = title, Description = description }, ct);

    public async Task<WalletDto?> GetWalletAsync(int userId, CancellationToken ct = default)
    {
        try
        {
            using var response = await httpClient.GetAsync($"api/wallets/{userId}", ct);
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<WalletDto>(ct)
                : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<CreditTransactionDto>> GetTransactionsAsync(int userId, CancellationToken ct = default)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<List<CreditTransactionDto>>($"api/wallets/{userId}/transactions", ct) ?? [];
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    public Task<ApiResult> RequestBookingAsync(int skillListingId, int learnerId, DateTime startTimeUtc, CancellationToken ct = default) =>
        PostAsync("api/bookings", new { SkillListingId = skillListingId, LearnerId = learnerId, StartTime = startTimeUtc }, ct);

    public Task<ApiResult> AcceptBookingAsync(int bookingId, int teacherId, CancellationToken ct = default) =>
        PostAsync($"api/bookings/{bookingId}/accept?teacherId={teacherId}", null, ct);

    public Task<ApiResult> RejectBookingAsync(int bookingId, int teacherId, CancellationToken ct = default) =>
        PostAsync($"api/bookings/{bookingId}/reject?teacherId={teacherId}", null, ct);

    public Task<ApiResult> CancelBookingAsync(int bookingId, int userId, CancellationToken ct = default) =>
        PostAsync($"api/bookings/{bookingId}/cancel?userId={userId}", null, ct);

    public Task<ApiResult> MarkDeliveredAsync(int bookingId, int teacherId, CancellationToken ct = default) =>
        PostAsync($"api/bookings/{bookingId}/mark-delivered?teacherId={teacherId}", null, ct);

    public Task<ApiResult> ConfirmCompletionAsync(int bookingId, int learnerId, CancellationToken ct = default) =>
        PostAsync($"api/bookings/{bookingId}/confirm-completion?learnerId={learnerId}", null, ct);

    public Task<ApiResult> AddReviewAsync(int bookingId, int reviewerId, int rating, string comment, CancellationToken ct = default) =>
        PostAsync("reviews", new { BookingId = bookingId, ReviewerId = reviewerId, Rating = rating, Comment = comment }, ct);

    private async Task<ApiResult> PostAsync(string uri, object? body, CancellationToken ct)
    {
        try
        {
            using var response = body is null
                ? await httpClient.PostAsync(uri, null, ct)
                : await httpClient.PostAsJsonAsync(uri, body, ct);

            return response.IsSuccessStatusCode
                ? ApiResult.Ok()
                : ApiResult.Fail(await ReadErrorAsync(response, ct));
        }
        catch (HttpRequestException)
        {
            return ApiResult.Fail("Could not reach the SkillSwap API. Is it running?");
        }
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            using var json = System.Text.Json.JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            foreach (var name in new[] { "error", "detail", "title" })
            {
                if (json.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object
                    && json.RootElement.TryGetProperty(name, out var value)
                    && value.ValueKind == System.Text.Json.JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(value.GetString()))
                    return value.GetString()!;
            }
        }
        catch
        {
        }
        return $"The request failed ({(int)response.StatusCode} {response.ReasonPhrase}).";
    }
    public async Task<DashboardDto?> GetDashboardAsync(int userId, CancellationToken ct = default)
    {
        try
        {
            using var response = await httpClient.GetAsync($"api/dashboard/{userId}", ct);
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<DashboardDto>(ct)
                : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}
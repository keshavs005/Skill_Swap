using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SkillSwap.API.Controllers;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Interfaces;
using SkillSwap.Domain.Enums;

namespace SkillSwap.ApiTests;

[TestClass]
public class WalletsControllerTests
{
    private Mock<IWalletService> _mockService = null!;
    private WalletsController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<IWalletService>();
        _controller = new WalletsController(_mockService.Object);
    }

    // Test 6
    [TestMethod]
    public async Task Get_KnownUser_ReturnsOkWithWallet()
    {
        // Arrange
        var wallet = new WalletDto(1, 1, 1m, 0m);
        _mockService.Setup(s => s.GetWalletAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(wallet);

        // Act
        var result = await _controller.Get(1, CancellationToken.None);

        // Assert
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var model = okResult.Value as WalletDto;
        Assert.IsNotNull(model);
        Assert.AreEqual(1m, model.AvailableCredits);
    }

    // Test 7
    [TestMethod]
    public async Task Get_UnknownUser_ReturnsNotFound()
    {
        // Arrange
        _mockService.Setup(s => s.GetWalletAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((WalletDto?)null);

        // Act
        var result = await _controller.Get(999, CancellationToken.None);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundResult));
    }

    // Test 8
    [TestMethod]
    public async Task Transactions_WhenCalled_ReturnsOkWithTransactions()
    {
        // Arrange
        var transactions = new List<CreditTransactionDto>
        {
            new CreditTransactionDto(2, 1, 1, 2, 1m, CreditTransactionType.CompletedTransfer, DateTime.UtcNow),
            new CreditTransactionDto(1, 1, 1, null, 1m, CreditTransactionType.Reservation, DateTime.UtcNow.AddMinutes(-5))
        };
        _mockService.Setup(s => s.GetTransactionsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(transactions);

        // Act
        var result = await _controller.Transactions(1, CancellationToken.None);

        // Assert
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var model = okResult.Value as IEnumerable<CreditTransactionDto>;
        Assert.IsNotNull(model);
        Assert.AreEqual(2, model.Count());
    }
}

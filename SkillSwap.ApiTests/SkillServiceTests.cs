using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Exceptions;
using SkillSwap.Infrastructure.Data;
using SkillSwap.Infrastructure.Services;

namespace SkillSwap.ApiTests;

// Same pattern as the Week 8 BookEFTestingSolution: a fresh EF Core in-memory
// database for every test, so the real service code and its rules are tested
// without SQL Server. EnsureCreated() loads our seed data
// (6 users, 6 categories, 12 listings; listing 1 is "Python fundamentals" taught by user 2).
[TestClass]
public class SkillServiceTests
{
    private SkillSwapDbContext _context = null!;
    private SkillService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SkillSwapDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new SkillSwapDbContext(options);
        _context.Database.EnsureCreated();
        _service = new SkillService(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
    }

    // Test 9
    [TestMethod]
    public async Task CreateAsync_ValidRequest_SavesListing()
    {
        // Arrange
        var request = new CreateSkillRequest(1, 1, "Chess openings", "Learn three classic openings");

        // Act
        var newId = await _service.CreateAsync(request);

        // Assert
        Assert.AreEqual(13, _context.SkillListings.Count());
        var saved = await _context.SkillListings.FindAsync(newId);
        Assert.IsNotNull(saved);
        Assert.AreEqual("Chess openings", saved.Title);
    }

    // Test 10
    [TestMethod]
    public async Task CreateAsync_UnknownCategory_ThrowsBusinessRuleException()
    {
        // Arrange
        var request = new CreateSkillRequest(1, 999, "Chess openings", "Learn three classic openings");

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request));
        Assert.AreEqual(12, _context.SkillListings.Count());
    }

    // Test 11
    [TestMethod]
    public async Task CreateAsync_DuplicateActiveTitle_ThrowsBusinessRuleException()
    {
        // Arrange (user 2 already teaches an active "Python fundamentals" listing)
        var request = new CreateSkillRequest(2, 1, "Python fundamentals", "Same title again");

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request));
        Assert.AreEqual(12, _context.SkillListings.Count());
    }

    // Test 12 (data-driven)
    [DataTestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public async Task CreateAsync_BlankTitle_ThrowsBusinessRuleException(string blankTitle)
    {
        // Arrange
        var request = new CreateSkillRequest(1, 1, blankTitle, "A description");

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request));
        Assert.AreEqual(12, _context.SkillListings.Count());
    }
}

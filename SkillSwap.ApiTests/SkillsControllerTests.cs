using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SkillSwap.API.Controllers;
using SkillSwap.Application.DTOs;
using SkillSwap.Application.Interfaces;

namespace SkillSwap.ApiTests;

// Same pattern as Lab 3: mock the interface the controller depends on,
// call the action, and check the IActionResult it returns.
[TestClass]
public class SkillsControllerTests
{
    private Mock<ISkillService> _mockService = null!;
    private SkillsController _controller = null!;
    private List<SkillListItem> _skills = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockService = new Mock<ISkillService>();
        _controller = new SkillsController(_mockService.Object);

        _skills = new List<SkillListItem>
        {
            new SkillListItem(1, "Python fundamentals", "Intro to Python", "Student 2", "Programming"),
            new SkillListItem(2, "Guitar basics", "First chords", "Student 3", "Music"),
            new SkillListItem(3, "Photoshop studio", "Layers and masks", "Student 4", "Design")
        };
    }

    // Test 1
    [TestMethod]
    public async Task Search_WhenCalled_ReturnsOkWithAllSkills()
    {
        // Arrange
        _mockService.Setup(s => s.SearchAsync(null, null, It.IsAny<CancellationToken>())).ReturnsAsync(_skills);

        // Act
        var result = await _controller.Get(null, null, CancellationToken.None);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var model = okResult.Value as IEnumerable<SkillListItem>;
        Assert.IsNotNull(model);
        Assert.AreEqual(3, model.Count());
    }

    // Test 2
    [TestMethod]
    public async Task Get_ValidId_ReturnsOkWithSkill()
    {
        // Arrange
        var skill = new SkillDetails(2, "Guitar basics", "First chords", 3, "Student 3", "Music");
        _mockService.Setup(s => s.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(skill);

        // Act
        var result = await _controller.Get(2, CancellationToken.None);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var model = okResult.Value as SkillDetails;
        Assert.IsNotNull(model);
        Assert.AreEqual(2, model.Id);
        Assert.AreEqual("Guitar basics", model.Title);
    }

    // Test 3 (data-driven)
    [DataTestMethod]
    [DataRow(999)]
    [DataRow(0)]
    [DataRow(-1)]
    public async Task Get_InvalidIds_ReturnsNotFound(int invalidId)
    {
        // Arrange
        _mockService.Setup(s => s.GetByIdAsync(invalidId, It.IsAny<CancellationToken>())).ReturnsAsync((SkillDetails?)null);

        // Act
        var result = await _controller.Get(invalidId, CancellationToken.None);

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(NotFoundResult));
    }

    // Test 4 (data-driven)
    [DataTestMethod]
    [DataRow(1, "Python fundamentals", "Programming")]
    [DataRow(2, "Guitar basics", "Music")]
    [DataRow(3, "Photoshop studio", "Design")]
    public async Task Get_ValidIds_ReturnsMatchingSkill(int id, string expectedTitle, string expectedCategory)
    {
        // Arrange
        var item = _skills.First(s => s.Id == id);
        var skill = new SkillDetails(item.Id, item.Title, item.Description, id + 1, item.TeacherName, item.CategoryName);
        _mockService.Setup(s => s.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(skill);

        // Act
        var result = await _controller.Get(id, CancellationToken.None);

        // Assert
        var okResult = result.Result as OkObjectResult;
        Assert.IsNotNull(okResult);
        var model = okResult.Value as SkillDetails;
        Assert.IsNotNull(model);
        Assert.AreEqual(id, model.Id);
        Assert.AreEqual(expectedTitle, model.Title);
        Assert.AreEqual(expectedCategory, model.CategoryName);
    }

    // Test 5
    [TestMethod]
    public async Task Post_ValidRequest_ReturnsCreatedAtActionAndCallsServiceOnce()
    {
        // Arrange
        var request = new CreateSkillRequest(1, 1, "Chess openings", "Learn three classic openings");
        _mockService.Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(13);

        // Act
        var result = await _controller.Post(request, CancellationToken.None);

        // Assert
        var createdResult = result as CreatedAtActionResult;
        Assert.IsNotNull(createdResult);
        Assert.AreEqual(13, createdResult.Value);
        _mockService.Verify(s => s.CreateAsync(request, It.IsAny<CancellationToken>()), Times.Once);
    }
}

# SLMS Project Unit Testing Guide

## Overview
This guide provides comprehensive unit testing strategies for the SLMS (Social Listening Management System) project, a .NET 6.0-based social media monitoring and analysis platform.

## Project Architecture Context
The SLMS project follows Clean Architecture principles with the following layers:
- **Entity Layer**: Data models and domain entities
- **Data Layer**: Data access and repository implementations
- **Domain Layer**: Business logic, services, and handlers
- **API Layer**: REST API controllers and endpoints
- **AI Layer**: AI/ML services and Gemini integration
- **Crawler Layer**: Web scraping and data collection services

## Testing Strategy

### 1. Entity Layer Testing
**Focus**: Data validation, relationships, and business rules

```csharp
// Example test structure for Users entity
[Test]
public void Users_WithValidEmail_ShouldBeValid()
{
    // Arrange
    var user = new Users
    {
        Email = "test@example.com",
        Phone = "1234567890",
        FullName = "Test User"
    };

    // Act
    var validationResults = ValidateModel(user);

    // Assert
    Assert.IsTrue(validationResults.Count == 0);
}

[Test]
public void Users_WithInvalidEmail_ShouldBeInvalid()
{
    // Arrange
    var user = new Users
    {
        Email = "invalid-email",
        Phone = "1234567890",
        FullName = "Test User"
    };

    // Act
    var validationResults = ValidateModel(user);

    // Assert
    Assert.IsTrue(validationResults.Count > 0);
    Assert.IsTrue(validationResults.Any(v => v.MemberNames.Contains("Email")));
}
```

**Test Coverage Areas**:
- Email validation
- Phone number validation
- Required field validation
- Entity relationships (Users -> Topics, Posts, etc.)
- Audit fields (CreatedDate, UpdatedDate, IsDeleted)

### 2. Domain Layer Testing
**Focus**: Business logic, service implementations, and command/query handlers

#### Service Testing
```csharp
[Test]
public async Task TopicService_CreateTopic_WithValidData_ShouldSucceed()
{
    // Arrange
    var mockRepository = new Mock<ITopicRepository>();
    var mockUnitOfWork = new Mock<IUnitOfWork>();
    var service = new TopicService(mockRepository.Object, mockUnitOfWork.Object);
    
    var createTopicCommand = new CreateTopicCommand
    {
        Name = "Test Topic",
        UserId = Guid.NewGuid(),
        SearchType = 1
    };

    mockRepository.Setup(r => r.AddAsync(It.IsAny<Topics>()))
                 .ReturnsAsync(new Topics { Id = Guid.NewGuid() });

    // Act
    var result = await service.CreateTopicAsync(createTopicCommand);

    // Assert
    Assert.IsNotNull(result);
    Assert.IsTrue(result.IsSuccess);
    mockRepository.Verify(r => r.AddAsync(It.IsAny<Topics>()), Times.Once);
    mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
}
```

#### Command/Query Handler Testing
```csharp
[Test]
public async Task CreateTopicHandler_WithValidCommand_ShouldCreateTopic()
{
    // Arrange
    var mockRepository = new Mock<ITopicRepository>();
    var mockUnitOfWork = new Mock<IUnitOfWork>();
    var handler = new CreateTopicHandler(mockRepository.Object, mockUnitOfWork.Object);
    
    var command = new CreateTopicCommand
    {
        Name = "Test Topic",
        UserId = Guid.NewGuid(),
        SearchType = 1
    };

    // Act
    var result = await handler.Handle(command, CancellationToken.None);

    // Assert
    Assert.IsNotNull(result);
    Assert.IsTrue(result.IsSuccess);
}
```

**Test Coverage Areas**:
- Business rule validation
- Service method implementations
- Command/Query handler logic
- AutoMapper configurations
- Validation logic
- Business workflows

### 3. Data Layer Testing
**Focus**: Repository implementations, database operations, and data access

```csharp
[Test]
public async Task TopicRepository_GetByUserId_ShouldReturnUserTopics()
{
    // Arrange
    var context = CreateInMemoryContext();
    var userId = Guid.NewGuid();
    var topics = new List<Topics>
    {
        new Topics { Id = Guid.NewGuid(), UserId = userId, Name = "Topic 1" },
        new Topics { Id = Guid.NewGuid(), UserId = userId, Name = "Topic 2" }
    };
    
    context.Topics.AddRange(topics);
    await context.SaveChangesAsync();
    
    var repository = new TopicRepository(context);

    // Act
    var result = await repository.GetByUserIdAsync(userId);

    // Assert
    Assert.AreEqual(2, result.Count());
    Assert.IsTrue(result.All(t => t.UserId == userId));
}
```

**Test Coverage Areas**:
- CRUD operations
- Query methods
- Filtering and sorting
- Pagination
- Relationship loading
- Transaction handling

### 4. API Layer Testing
**Focus**: Controller actions, request/response handling, and HTTP status codes

```csharp
[Test]
public async Task TopicsController_GetTopics_WithValidUserId_ShouldReturnOk()
{
    // Arrange
    var mockService = new Mock<ITopicService>();
    var topics = new List<TopicViewModel>
    {
        new TopicViewModel { Id = Guid.NewGuid(), Name = "Topic 1" },
        new TopicViewModel { Id = Guid.NewGuid(), Name = "Topic 2" }
    };
    
    mockService.Setup(s => s.GetTopicsByUserIdAsync(It.IsAny<Guid>()))
               .ReturnsAsync(topics);
    
    var controller = new TopicsController(mockService.Object);

    // Act
    var result = await controller.GetTopics(Guid.NewGuid());

    // Assert
    var okResult = result as OkObjectResult;
    Assert.IsNotNull(okResult);
    Assert.AreEqual(200, okResult.StatusCode);
    
    var returnedTopics = okResult.Value as List<TopicViewModel>;
    Assert.AreEqual(2, returnedTopics.Count);
}
```

**Test Coverage Areas**:
- HTTP status codes
- Request validation
- Response formatting
- Authentication/Authorization
- Error handling
- Model binding

### 5. AI Layer Testing
**Focus**: AI service integration, model configurations, and response processing

```csharp
[Test]
public async Task AIService_AnalyzeSentiment_WithValidContent_ShouldReturnSentiment()
{
    // Arrange
    var mockGeminiClient = new Mock<IGeminiClient>();
    var mockConfiguration = new Mock<IOptions<GeminiApiSettings>>();
    
    mockConfiguration.Setup(c => c.Value).Returns(new GeminiApiSettings
    {
        ApiKey = "test-key",
        BaseUrl = "https://test.com",
        ModelName = "gemini-2.0-flash"
    });
    
    var service = new AIService(mockGeminiClient.Object, mockConfiguration.Object);
    var content = "This is a positive message about our product!";

    // Act
    var result = await service.AnalyzeSentimentAsync(content);

    // Assert
    Assert.IsNotNull(result);
    Assert.IsTrue(Enum.IsDefined(typeof(Sentiment), result));
}
```

**Test Coverage Areas**:
- AI model integration
- Configuration validation
- Response processing
- Error handling for AI failures
- Rate limiting
- Content validation

### 6. Crawler Layer Testing
**Focus**: Web scraping logic, data extraction, and platform-specific handling

```csharp
[Test]
public async Task FacebookCrawler_CrawlPosts_WithValidUrl_ShouldExtractPosts()
{
    // Arrange
    var mockHttpClient = new Mock<IHttpClient>();
    var mockHtmlParser = new Mock<IHtmlParser>();
    var crawler = new FacebookCrawler(mockHttpClient.Object, mockHtmlParser.Object);
    
    var url = "https://facebook.com/test-page";
    var htmlContent = "<html><body><div class='post'>Test post content</div></body></html>";

    // Act
    var result = await crawler.CrawlPostsAsync(url);

    // Assert
    Assert.IsNotNull(result);
    Assert.IsTrue(result.Any());
}
```

**Test Coverage Areas**:
- HTML parsing
- Data extraction logic
- Platform-specific handling
- Error handling for network issues
- Rate limiting compliance
- Data validation

### 7. Integration Testing
**Focus**: Component interactions and end-to-end workflows

```csharp
[Test]
public async Task TopicCreationWorkflow_WithValidData_ShouldCompleteSuccessfully()
{
    // Arrange
    var services = CreateTestServices();
    var command = new CreateTopicCommand
    {
        Name = "Integration Test Topic",
        UserId = Guid.NewGuid(),
        SearchType = 1
    };

    // Act
    var result = await services.TopicService.CreateTopicAsync(command);
    var createdTopic = await services.TopicRepository.GetByIdAsync(result.Data.Id);

    // Assert
    Assert.IsTrue(result.IsSuccess);
    Assert.IsNotNull(createdTopic);
    Assert.AreEqual(command.Name, createdTopic.Name);
}
```

## Testing Tools and Frameworks

### Required NuGet Packages
```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
<PackageReference Include="NUnit" Version="3.14.0" />
<PackageReference Include="NUnit3TestAdapter" Version="4.5.0" />
<PackageReference Include="Moq" Version="4.20.70" />
<PackageReference Include="FluentAssertions" Version="6.12.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="6.0.36" />
<PackageReference Include="AutoFixture" Version="4.18.0" />
<PackageReference Include="AutoFixture.NUnit3" Version="4.18.0" />
```

### Test Project Structure
```
SLMS.Tests/
├── SLMS.Entity.Tests/
├── SLMS.Data.Tests/
├── SLMS.Domain.Tests/
├── SLMS.API.Tests/
├── SLMS.AI.Tests/
├── SLMS.Crawler.Tests/
└── SLMS.Integration.Tests/
```

## Mocking Strategy

### Repository Mocking
```csharp
public class MockRepositoryFactory
{
    public static Mock<ITopicRepository> CreateTopicRepository()
    {
        var mock = new Mock<ITopicRepository>();
        
        // Setup common repository methods
        mock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Guid id) => new Topics { Id = id, Name = "Test Topic" });
            
        return mock;
    }
}
```

### Service Mocking
```csharp
public class MockServiceFactory
{
    public static Mock<ITopicService> CreateTopicService()
    {
        var mock = new Mock<ITopicService>();
        
        mock.Setup(s => s.CreateTopicAsync(It.IsAny<CreateTopicCommand>()))
            .ReturnsAsync(Result<Guid>.Success(Guid.NewGuid()));
            
        return mock;
    }
}
```

## Test Data Management

### Test Data Builders
```csharp
public class TopicBuilder
{
    private Topics _topic = new Topics();
    
    public TopicBuilder WithId(Guid id)
    {
        _topic.Id = id;
        return this;
    }
    
    public TopicBuilder WithName(string name)
    {
        _topic.Name = name;
        return this;
    }
    
    public TopicBuilder WithUserId(Guid userId)
    {
        _topic.UserId = userId;
        return this;
    }
    
    public Topics Build()
    {
        return _topic;
    }
}

// Usage
var topic = new TopicBuilder()
    .WithId(Guid.NewGuid())
    .WithName("Test Topic")
    .WithUserId(Guid.NewGuid())
    .Build();
```

### In-Memory Database Setup
```csharp
public static DbContext CreateInMemoryContext()
{
    var options = new DbContextOptionsBuilder<SLMSContext>()
        .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
        .Options;
    
    return new SLMSContext(options);
}
```

## Performance Testing Considerations

### Test Execution Time
- Unit tests should execute in < 100ms
- Integration tests should execute in < 1s
- Use `[Timeout(5000)]` attribute for long-running tests

### Memory Usage
- Dispose of test resources properly
- Use `using` statements for disposable objects
- Clean up test data after each test

## Code Coverage Goals

### Minimum Coverage Targets
- **Entity Layer**: 95%
- **Domain Layer**: 90%
- **Data Layer**: 85%
- **API Layer**: 80%
- **AI Layer**: 75%
- **Crawler Layer**: 80%

### Coverage Exclusions
- Auto-generated code
- Configuration classes
- Exception handling (unless custom logic)
- Logging statements

## Continuous Integration

### Test Execution in CI/CD
```yaml
# .gitlab-ci.yml example
test:
  stage: test
  script:
    - dotnet restore
    - dotnet build --no-restore
    - dotnet test --no-build --verbosity normal --collect:"XPlat Code Coverage"
  coverage: '/Total\s*\|\s*(\d+\.\d+)%/'
```

## Best Practices

### Test Naming Convention
```
[UnitOfWork]_[Scenario]_[ExpectedResult]
Example: TopicService_CreateTopic_WithValidData_ShouldSucceed
```

### Test Organization
- One test per method/behavior
- Arrange-Act-Assert pattern
- Descriptive test names
- Group related tests in test classes

### Assertion Guidelines
- Use specific assertions (avoid `Assert.IsTrue` for complex conditions)
- Test one concept per test method
- Use meaningful error messages
- Verify both positive and negative scenarios

### Error Handling Testing
```csharp
[Test]
public async Task TopicService_CreateTopic_WithInvalidData_ShouldReturnError()
{
    // Arrange
    var service = CreateTopicService();
    var invalidCommand = new CreateTopicCommand { Name = "" };

    // Act
    var result = await service.CreateTopicAsync(invalidCommand);

    // Assert
    Assert.IsFalse(result.IsSuccess);
    Assert.IsNotNull(result.ErrorMessage);
    Assert.Contains("Name is required", result.ErrorMessage);
}
```

## Conclusion

This testing guide provides a comprehensive approach to unit testing the SLMS project. Follow these guidelines to ensure:

1. **Code Quality**: High test coverage and reliable code
2. **Maintainability**: Easy to modify and extend
3. **Documentation**: Tests serve as living documentation
4. **Confidence**: Safe refactoring and deployment
5. **Performance**: Fast test execution and feedback

Remember to adapt these guidelines based on your team's preferences and project-specific requirements. 
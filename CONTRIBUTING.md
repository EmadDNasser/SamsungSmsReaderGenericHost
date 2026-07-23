# Contributing Guidelines

Thank you for your interest in contributing to Samsung SMS Reader! 🎉

## Code of Conduct

Be respectful, inclusive, and professional. We're all here to learn and help.

## How to Contribute

### 1. Report Bugs

Found a bug? Please create an issue with:

- **Description**: Clear description of the issue
- **Steps to Reproduce**: How to reproduce the bug
- **Expected Behavior**: What should happen
- **Actual Behavior**: What actually happens
- **Environment**: OS, .NET version, device info
- **Logs**: Relevant error logs

**Example:**
```
**Description**: Screen wake fails on Samsung Galaxy S21

**Steps to Reproduce**:
1. Connect Samsung S21 via USB
2. Run with screen OFF
3. App attempts to wake screen
4. Screen remains OFF

**Expected**: Screen turns ON
**Actual**: Screen stays OFF

**Logs**: [Include error output]
```

### 2. Suggest Features

Have an idea? Open an issue with:

- **Feature Description**: What you want to build
- **Use Case**: Why you need it
- **Proposed Solution**: How it could work
- **Alternatives**: Other approaches considered

**Example:**
```
**Feature**: Support for Google Messages app

**Use Case**: Not all devices use Samsung Messages

**Solution**: Create ServiceInterface for different SMS apps

**Alternatives**: Detect installed SMS app automatically
```

### 3. Submit Code Changes

#### Fork and Clone
```bash
# Fork on GitHub
git clone https://github.com/yourusername/SamsungSmsReader.git
cd SamsungSmsReader
```

#### Create Feature Branch
```bash
git checkout -b feature/your-feature-name
# or
git checkout -b fix/your-bug-fix
```

#### Make Changes
- Write clean, readable code
- Follow C# naming conventions
- Add comments for complex logic
- Update documentation

#### Add Tests
```csharp
[Fact]
public void TestYourFeature()
{
    // Arrange
    var service = new YourService();
    
    // Act
    var result = service.DoSomething();
    
    // Assert
    Assert.NotNull(result);
}
```

#### Commit and Push
```bash
git add .
git commit -m "feat: add new feature"
git push origin feature/your-feature-name
```

#### Create Pull Request
1. Go to GitHub repository
2. Click "New Pull Request"
3. Select your branch
4. Fill out PR template
5. Submit for review

## Coding Standards

### Naming Conventions

```csharp
// Classes: PascalCase
public class SmsReaderService { }

// Methods: PascalCase
public void ReadSmsFromSender() { }

// Parameters: camelCase
public void DoSomething(string senderName) { }

// Private fields: _camelCase
private Logger _logger;

// Constants: UPPER_SNAKE_CASE
private const int TIMEOUT_SECONDS = 15;
```

### Code Style

```csharp
// Good
public bool IsDeviceConnected()
{
    if (!device.IsOnline)
        return false;
    
    return true;
}

// Bad
public bool IsDeviceConnected() { if(!device.IsOnline) return false; return true; }
```

### Documentation

```csharp
/// <summary>
/// Checks if the Android device is connected via ADB
/// </summary>
/// <returns>True if device is connected, false otherwise</returns>
public bool IsDeviceConnected()
{
    // Implementation
}

// Inline comments for complex logic
if (output.Contains("device") && !output.Contains("offline"))
{
    // Device is online and responding
    return true;
}
```

## Testing Requirements

### Write Tests For:
- New features
- Bug fixes
- Edge cases
- Error handling

### Test Structure

```csharp
public class SmsReaderTests
{
    // Arrange: Set up test data
    // Act: Execute the test
    // Assert: Verify results
    
    [Fact]
    public void TestScreenOn_ReturnsTrue_WhenScreenIsActive()
    {
        // Arrange
        var logger = new MockLogger();
        var service = new SmsReaderService(logger);
        
        // Act
        var result = service.IsScreenOn();
        
        // Assert
        Assert.True(result);
    }
}
```

## Commit Message Format

```
<type>: <subject>

<body>

<footer>
```

### Types
- **feat**: New feature
- **fix**: Bug fix
- **docs**: Documentation changes
- **test**: Test additions/changes
- **refactor**: Code refactoring
- **perf**: Performance improvements
- **style**: Code style changes

### Examples

```
feat: add support for Google Messages app

- Implement GoogleMessagesAdapter
- Add SMS sender detection
- Update integration tests

Closes #123
```

```
fix: handle screen wake failure on locked devices

Previously failed when device had PIN lock.
Now prompts user to unlock manually.

Fixes #456
```

## Pull Request Process

1. **Update Documentation**
   - Update README.md if needed
   - Update USAGE.md for new features
   - Update ARCHITECTURE.md for technical changes

2. **Add Tests**
   - Unit tests for new code
   - Integration tests for workflows
   - Maintain >80% code coverage

3. **Code Review**
   - Respond to reviewer feedback
   - Make requested changes
   - Update PR if needed

4. **Merge**
   - Squash commits if requested
   - Delete feature branch
   - Close related issues

## Development Setup

### Local Development Environment

```bash
# Clone repository
git clone https://github.com/yourusername/SamsungSmsReader.git
cd SamsungSmsReader

# Create development branch
git checkout -b develop

# Restore dependencies
dotnet restore

# Build
dotnet build

# Run tests
dotnet test

# Run application
dotnet run
```

### Project Structure for Development

```
SamsungSmsReader/
├── src/                    # Source code
│   ├── Program.cs
│   ├── App.cs
│   ├── SmsReaderService.cs
│   ├── Logger.cs
│   └── SmsData.cs
├── tests/                  # Unit tests
│   └── SmsReaderTests.cs
├── examples/               # Examples
│   ├── PaymentTest.cs
│   ├── MobileAppTest.cs
│   └── ApiTest.cs
├── docs/                   # Documentation
│   ├── README.md
│   ├── SETUP.md
│   ├── USAGE.md
│   └── ARCHITECTURE.md
└── SamsungSmsReader.csproj
```

## Areas for Contribution

### High Priority
- [ ] iOS support
- [ ] Support for other SMS apps (Google Messages, POCO)
- [ ] REST API wrapper
- [ ] Docker containerization
- [ ] Performance optimization

### Medium Priority
- [ ] Cloud logging integration
- [ ] Slack/Teams notifications
- [ ] Advanced retry logic
- [ ] Configuration file support
- [ ] Batch SMS reading

### Low Priority
- [ ] Dashboard UI
- [ ] Web interface
- [ ] Mobile app
- [ ] Analytics

## Getting Help

- **Documentation**: Check [README.md](README.md), [SETUP.md](SETUP.md), [USAGE.md](USAGE.md)
- **Issues**: Search existing issues first
- **Discussions**: Join GitHub Discussions
- **Email**: Contact maintainer directly

## Code Review Checklist

When reviewing code, check:

- [ ] Code follows naming conventions
- [ ] Functions have documentation
- [ ] Tests are included
- [ ] Error handling is present
- [ ] Logging is appropriate
- [ ] No hardcoded values
- [ ] Performance is acceptable
- [ ] Security is considered
- [ ] Documentation is updated

## Release Process

1. Update version in .csproj
2. Update CHANGELOG
3. Create release notes
4. Tag release in Git
5. Push to NuGet (if applicable)

## Questions?

- Open an issue
- Start a discussion
- Email the maintainer
- Check existing documentation

---

**Thank you for contributing!** 🙏

Your contributions help make this project better for everyone.

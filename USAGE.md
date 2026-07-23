# Usage Guide

## Quick Start

### Basic SMS Reading

```bash
dotnet run
```

This will:
1. Check device connection
2. Detect screen state
3. Wake device (if OFF)
4. Navigate to home screen
5. Open Samsung Messages
6. Extract latest SMS
7. Return to home screen
8. Restore screen state

## Integration Examples

### 1. Selenium Payment Testing

Create a new file `PaymentTest.cs`:

```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Threading;

namespace SamsungSmsReader.Examples
{
    public class PaymentTest
    {
        private IWebDriver _driver;
        private readonly SmsReaderService _smsReader;
        private readonly Logger _logger;

        public PaymentTest(SmsReaderService smsReader, Logger logger)
        {
            _smsReader = smsReader;
            _logger = logger;
        }

        public void TestPaymentWithOtp()
        {
            _driver = new ChromeDriver();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));

            try
            {
                // Navigate to payment page
                _driver.Navigate().GoToUrl("https://payment.example.com");

                // Fill payment details
                _driver.FindElement(By.Id("card_number")).SendKeys("4111111111111111");
                _driver.FindElement(By.Id("expiry")).SendKeys("12/25");
                _driver.FindElement(By.Id("cvv")).SendKeys("123");
                _driver.FindElement(By.Id("amount")).SendKeys("100.00");

                // Submit payment
                _driver.FindElement(By.Id("submit_button")).Click();

                // SMS will be sent, read it
                _logger.WriteLine("Reading SMS for OTP...");
                SmsData sms = _smsReader.ReadSmsFromSender("PaymentBank");

                if (sms == null)
                {
                    _logger.WriteLine("Failed to read SMS");
                    return;
                }

                // Extract OTP (6 digits)
                string otp = ExtractOtp(sms.Message);
                if (string.IsNullOrEmpty(otp))
                {
                    _logger.WriteLine("No OTP found in SMS");
                    return;
                }

                // Wait for OTP input field
                var otpInput = wait.Until(
                    ExpectedConditions.PresenceOfElementLocated(By.Id("otp_input"))
                );

                // Enter OTP
                otpInput.SendKeys(otp);
                _logger.WriteLine($"OTP entered: {otp}");

                // Verify OTP
                _driver.FindElement(By.Id("verify_button")).Click();

                // Check success message
                var successMsg = wait.Until(
                    ExpectedConditions.PresenceOfElementLocated(By.ClassName("success_message"))
                );

                _logger.WriteLine("✓ Payment successful!");
            }
            finally
            {
                _driver?.Quit();
            }
        }

        private string ExtractOtp(string message)
        {
            var patterns = new[]
            {
                @"\b(\d{6})\b",
                @"code[:\s]+(\d{6})",
                @"OTP[:\s]+(\d{6})"
            };

            foreach (var pattern in patterns)
            {
                var match = System.Text.RegularExpressions.Regex.Match(
                    message, 
                    pattern, 
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase
                );

                if (match.Success)
                    return match.Groups[1].Value;
            }

            return null;
        }
    }
}
```

### 2. Appium Mobile App Testing

Create `MobileAppTest.cs`:

```csharp
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using System;

namespace SamsungSmsReader.Examples
{
    public class MobileAppTest
    {
        private AndroidDriver _driver;
        private readonly SmsReaderService _smsReader;
        private readonly Logger _logger;

        public MobileAppTest(SmsReaderService smsReader, Logger logger)
        {
            _smsReader = smsReader;
            _logger = logger;
        }

        public void TestMobileRegistration()
        {
            var options = new AppiumOptions();
            options.AddAdditionalCapability("platformName", "Android");
            options.AddAdditionalCapability("deviceName", "emulator-5554");
            options.AddAdditionalCapability("app", "/path/to/app.apk");

            _driver = new AndroidDriver(
                new Uri("http://localhost:4723/wd/hub"),
                options
            );

            try
            {
                // Fill email
                _driver.FindElement(By.Id("email_input")).SendKeys("user@example.com");

                // Click register button
                _driver.FindElement(By.Id("register_button")).Click();

                // SMS will be sent
                SmsData sms = _smsReader.ReadSmsFromSender("AppName");

                if (sms != null)
                {
                    string code = ExtractCode(sms.Message);
                    
                    // Enter verification code
                    var codeInput = _driver.FindElement(By.Id("verification_code"));
                    codeInput.SendKeys(code);

                    // Verify
                    _driver.FindElement(By.Id("verify_button")).Click();

                    _logger.WriteLine("✓ Registration successful!");
                }
            }
            finally
            {
                _driver?.Quit();
            }
        }

        private string ExtractCode(string message)
        {
            var match = System.Text.RegularExpressions.Regex.Match(
                message, 
                @"\b(\d{6})\b"
            );
            return match.Success ? match.Groups[1].Value : null;
        }
    }
}
```

### 3. REST API Testing

Create `ApiTest.cs`:

```csharp
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace SamsungSmsReader.Examples
{
    public class ApiTest
    {
        private readonly SmsReaderService _smsReader;
        private readonly Logger _logger;
        private readonly HttpClient _httpClient;

        public ApiTest(SmsReaderService smsReader, Logger logger)
        {
            _smsReader = smsReader;
            _logger = logger;
            _httpClient = new HttpClient();
        }

        public async Task<bool> TestUserRegistrationWithSmsVerification()
        {
            try
            {
                // Step 1: Register user
                _logger.WriteLine("Registering user...");
                var registerRequest = new
                {
                    email = "user@example.com",
                    password = "SecurePassword123"
                };

                var content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(registerRequest),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync(
                    "https://api.example.com/register",
                    content
                );

                if (!response.IsSuccessStatusCode)
                {
                    _logger.WriteLine("Registration failed");
                    return false;
                }

                _logger.WriteLine("Registration successful, SMS sent...");

                // Step 2: Read SMS
                SmsData sms = _smsReader.ReadSmsFromSender("MyApp");

                if (sms == null)
                {
                    _logger.WriteLine("Failed to read SMS");
                    return false;
                }

                // Step 3: Extract verification code
                string code = ExtractCode(sms.Message);
                if (string.IsNullOrEmpty(code))
                {
                    _logger.WriteLine("No verification code found");
                    return false;
                }

                // Step 4: Verify email
                _logger.WriteLine($"Verifying with code: {code}");
                var verifyRequest = new
                {
                    email = "user@example.com",
                    code = code
                };

                content = new StringContent(
                    System.Text.Json.JsonSerializer.Serialize(verifyRequest),
                    System.Text.Encoding.UTF8,
                    "application/json"
                );

                response = await _httpClient.PostAsync(
                    "https://api.example.com/verify-email",
                    content
                );

                if (response.IsSuccessStatusCode)
                {
                    _logger.WriteLine("✓ Email verified successfully!");
                    return true;
                }
                else
                {
                    _logger.WriteLine("Email verification failed");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.WriteLine($"Error: {ex.Message}");
                return false;
            }
        }

        private string ExtractCode(string message)
        {
            var match = System.Text.RegularExpressions.Regex.Match(
                message,
                @"\b(\d{6})\b"
            );
            return match.Success ? match.Groups[1].Value : null;
        }
    }
}
```

### 4. Unit Testing

Create `SmsReaderTests.cs`:

```csharp
using Xunit;

namespace SamsungSmsReader.Tests
{
    public class SmsReaderTests
    {
        [Fact]
        public void TestOtpExtraction()
        {
            // Arrange
            string message = "Your verification code is 123456";
            var pattern = @"\b(\d{6})\b";

            // Act
            var match = System.Text.RegularExpressions.Regex.Match(message, pattern);

            // Assert
            Assert.True(match.Success);
            Assert.Equal("123456", match.Groups[1].Value);
        }

        [Fact]
        public void TestMultipleCodePatterns()
        {
            // Test different OTP formats
            var testCases = new[]
            {
                ("Your code: 123456", "123456"),
                ("OTP: 654321", "654321"),
                ("Code is 999888", "999888")
            };

            foreach (var (message, expected) in testCases)
            {
                var patterns = new[]
                {
                    @"\b(\d{6})\b",
                    @"code[:\s]+(\d{6})",
                    @"OTP[:\s]+(\d{6})"
                };

                bool found = false;
                foreach (var pattern in patterns)
                {
                    var match = System.Text.RegularExpressions.Regex.Match(
                        message,
                        pattern,
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase
                    );

                    if (match.Success)
                    {
                        Assert.Equal(expected, match.Groups[1].Value);
                        found = true;
                        break;
                    }
                }

                Assert.True(found);
            }
        }
    }
}
```

## Configuration

### Change Target SMS Sender

Edit `App.cs`:

```csharp
string targetSender = "YourSender";  // Change this
_smsReaderService.OpenSamsungMessagesThread(targetSender);
```

### Custom Log File Location

Edit `Program.cs`:

```csharp
services.AddSingleton(new Logger(
    Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory,
        "custom_log.txt"  // Change this
    )
));
```

### Extend OTP Patterns

Edit `SmsReaderService.cs` and add new patterns:

```csharp
private string ExtractOtpFromMessage(string messageBody)
{
    if (string.IsNullOrEmpty(messageBody)) return null;

    var patterns = new[]
    {
        @"\b(\d{6})\b",           // 6 digits
        @"\b(\d{8})\b",           // 8 digits
        @"code[:\s]+(\d{6})",     // "code: 123456"
        @"OTP[:\s]+(\d{6})",      // "OTP: 123456"
        @"pin[:\s]+(\d{4,6})",    // "pin: 1234" or "pin: 123456"
        // Add your custom patterns here
    };

    foreach (var pattern in patterns)
    {
        var match = Regex.Match(messageBody, pattern, RegexOptions.IgnoreCase);
        if (match.Success)
            return match.Groups[1].Value;
    }

    return null;
}
```

## Best Practices

### 1. Always Check Device Connection
```csharp
if (!_smsReaderService.IsDeviceConnected())
{
    _logger.WriteLine("Device not connected");
    return;
}
```

### 2. Add Retry Logic
```csharp
int attempts = 0;
SmsData sms = null;

while (attempts < 3 && sms == null)
{
    sms = _smsReader.ReadSmsFromSender("Bank");
    if (sms == null)
        System.Threading.Thread.Sleep(2000);
    attempts++;
}
```

### 3. Parse Logs for Debugging
```bash
# Find errors in log
grep ERROR sms_reader_log.txt

# Get last 50 lines
tail -50 sms_reader_log.txt
```

### 4. Use Try-Catch Blocks
```csharp
try
{
    // Your test code
}
catch (Exception ex)
{
    _logger.WriteLine($"Test failed: {ex.Message}");
    // Cleanup
}
```

## Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| Device not found | Check connection: `adb devices` |
| SMS not read | Verify SMS sender matches |
| OTP not extracted | Check SMS format matches regex |
| Screen won't wake | Device may be locked |
| XML empty | Samsung Messages may not be focused |

---

Need more help? Check [README.md](README.md) or [SETUP.md](SETUP.md)

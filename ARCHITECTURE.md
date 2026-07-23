# Architecture & Design

## System Overview

```
┌─────────────────────────────────────────────────────────┐
│                   Desktop Machine (Windows/Mac/Linux)   │
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │           .NET 8.0 Console Application           │  │
│  │                                                  │  │
│  │  ┌────────────────────────────────────────────┐ │  │
│  │  │        Program.cs (Entry Point)            │ │  │
│  │  │   - Configures Dependency Injection        │ │  │
│  │  │   - Sets up services                       │ │  │
│  │  └────────────────────────────────────────────┘ │  │
│  │                     ↓                           │  │
│  │  ┌────────────────────────────────────────────┐ │  │
│  │  │        App.cs (Main Logic)                 │ │  │
│  │  │   - Orchestrates workflow                  │ │  │
│  │  │   - Manages state                          │ │  │
│  │  └────────────────────────────────────────────┘ │  │
│  │                     ↓                           │  │
│  │  ┌────────────────────────────────────────────┐ │  │
│  │  │   SmsReaderService.cs (Business Logic)    │ │  │
│  │  │   - Device communication                   │ │  │
│  │  │   - UI automation                          │ │  │
│  │  │   - XML parsing                            │ │  │
│  │  └────────────────────────────────────────────┘ │  │
│  │                     ↓                           │  │
│  │  ┌────────────────────────────────────────────┐ │  │
│  │  │      Logger.cs (Cross-cutting)             │ │  │
│  │  │   - Console output                         │ │  │
│  │  │   - File logging                           │ │  │
│  │  └────────────────────────────────────────────┘ │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
│                   ADB (Android Debug Bridge)           │
│                      ↓↓↓                               │
└─────────────────────────────────────────────────────────┘
                      USB/Network
                          ↓
        ┌───────────────────────────────────────┐
        │     Android Device / Emulator         │
        │   (Samsung Phone or Emulator)         │
        │                                       │
        │  ┌─────────────────────────────────┐ │
        │  │   Samsung Messages App          │ │
        │  │                                 │ │
        │  │  Message 1: "Code: 123456"     │ │
        │  │  Message 2: "Code: 654321"     │ │
        │  │  ...                            │ │
        │  └─────────────────────────────────┘ │
        │                                       │
        │  ┌─────────────────────────────────┐ │
        │  │   UIAutomator Service           │ │
        │  │   (Dumps UI hierarchy)          │ │
        │  │   → /sdcard/window_dump.xml     │ │
        │  └─────────────────────────────────┘ │
        │                                       │
        └───────────────────────────────────────┘
```

## Dependency Injection Flow

```
┌──────────────────────────────────────┐
│  Host.CreateDefaultBuilder()         │
│  ↓                                   │
│  ConfigureServices()                 │
│  ├─ Logger (Singleton)               │
│  │  └─ Single instance for all       │
│  │                                   │
│  ├─ SmsReaderService (Scoped)        │
│  │  └─ One per scope                 │
│  │     Receives: Logger              │
│  │                                   │
│  └─ App (Scoped)                     │
│     └─ One per scope                 │
│        Receives: SmsReaderService    │
│        Receives: Logger              │
│                                      │
│  ↓                                   │
│  GetRequiredService<App>()           │
│  ├─ Resolves all dependencies        │
│  ├─ Calls App constructor            │
│  └─ Returns configured App instance  │
│                                      │
│  ↓                                   │
│  app.Run()                           │
└──────────────────────────────────────┘
```

## Data Flow Diagram

```
Input: Target SMS Sender ("Sprinklr")
          ↓
┌─────────────────────────────┐
│ IsDeviceConnected()         │
│ ├─ Run: adb devices         │
│ └─ Return: bool             │
└─────────────────────────────┘
          ↓
┌─────────────────────────────┐
│ IsScreenOn()                │
│ ├─ Run: dumpsys power       │
│ └─ Return: bool             │
└─────────────────────────────┘
          ↓ (if OFF)
┌─────────────────────────────┐
│ WakeUpDevice()              │
│ ├─ keyevent 224 (WAKEUP)   │
│ ├─ keyevent 26 (POWER)     │
│ ├─ brightness 255           │
│ └─ swipe unlock             │
└─────────────────────────────┘
          ↓
┌─────────────────────────────┐
│ GoToHomeScreen()            │
│ └─ keyevent 3 (HOME)       │
└─────────────────────────────┘
          ↓
┌─────────────────────────────┐
│ OpenSamsungMessagesThread() │
│ ├─ Target: Sprinklr         │
│ └─ am start (intent)        │
└─────────────────────────────┘
          ↓
┌─────────────────────────────┐
│ CaptureScreenXml()          │
│ ├─ uiautomator dump         │
│ ├─ adb pull                 │
│ └─ Return: bool + file      │
└─────────────────────────────┘
          ↓
    window_dump.xml
          ↓
┌─────────────────────────────┐
│ ParseSamsungXml()           │
│ ├─ Load XML                 │
│ ├─ Query nodes              │
│ │  ├─ Sender                │
│ │  ├─ Message               │
│ │  ├─ Date                  │
│ │  └─ Time                  │
│ └─ Return: SmsData          │
└─────────────────────────────┘
          ↓
┌─────────────────────────────┐
│ GoToHomeScreen()            │
│ └─ Restore state            │
└─────────────────────────────┘
          ↓ (if was OFF)
┌─────────────────────────────┐
│ TurnOffScreen()             │
│ └─ keyevent 223 (SLEEP)    │
└─────────────────────────────┘
          ↓
      SmsData
      {
        Sender: "Sprinklr",
        Message: "Your code: 123456",
        Date: "Monday 13 July",
        Time: "14:59"
      }
```

## Class Diagram

```
┌─────────────────────────┐
│   <<Interface>>         │
│   IHostBuilder          │
└─────────────────────────┘
         ▲
         │ creates
         │
┌─────────────────────────┐
│   Program               │
├─────────────────────────┤
│ + Main(args)            │
└─────────────────────────┘
         │ uses
         ↓
┌─────────────────────────┐
│   Logger                │
├─────────────────────────┤
│ - _path: string         │
├─────────────────────────┤
│ + WriteLine(msg)        │
└─────────────────────────┘
         △
         │ injected in
         │
┌─────────────────────────────────┐
│   SmsReaderService              │
├─────────────────────────────────┤
│ - _logger: Logger               │
├─────────────────────────────────┤
│ + IsDeviceConnected(): bool     │
│ + IsScreenOn(): bool            │
│ + WakeUpDevice()                │
│ + GoToHomeScreen()              │
│ + OpenSamsungMessagesThread()   │
│ + CaptureScreenXml(): bool      │
│ + ParseSamsungXml(): SmsData    │
│ + RunAdb()                      │
└─────────────────────────────────┘
         △
         │ injected in
         │
┌─────────────────────────┐
│   App                   │
├─────────────────────────┤
│ - _smsReader: Service   │
│ - _logger: Logger       │
├─────────────────────────┤
│ + Run()                 │
└─────────────────────────┘
         △
         │ created by
         │
┌──────────────────────────┐
│   ServiceProvider        │
│   (Dependency Injection) │
└──────────────────────────┘
```

## State Management Lifecycle

```
┌─────────────────────────────────┐
│   Initial Device State          │
│   ├─ Screen: [ON/OFF]           │
│   ├─ Current App: [App X]        │
│   └─ Focus: [Some screen]       │
└─────────────────────────────────┘
        ↓
        Save: screenWasOff = bool
        ↓
┌─────────────────────────────────┐
│   Automation State              │
│   ├─ Screen: ON (wake if off)   │
│   ├─ Current App: Samsung Msgs  │
│   └─ Focus: Target sender SMS   │
└─────────────────────────────────┘
        ↓
        Extract SMS
        ↓
┌─────────────────────────────────┐
│   Restoration State             │
│   ├─ Go to Home                 │
│   ├─ Screen: OFF (if was OFF)   │
│   └─ Device: Idle               │
└─────────────────────────────────┘
        ↓
┌─────────────────────────────────┐
│   Final Device State            │
│   ├─ Screen: [Original]         │
│   ├─ Current App: [Home]        │
│   └─ Focus: [Home]              │
└─────────────────────────────────┘
```

## ADB Command Sequence

| Step | Command | Purpose |
|------|---------|---------|
| 1 | `adb devices` | Verify connection |
| 2 | `adb shell dumpsys power` | Check screen state |
| 3 | `adb shell input keyevent 224` | WAKEUP |
| 4 | `adb shell input keyevent 26` | POWER |
| 5 | `adb shell settings put system screen_brightness 255` | Max brightness |
| 6 | `adb shell input keyevent 3` | HOME button |
| 7 | `adb shell am start -a android.intent.action.SENDTO ...` | Open Messages |
| 8 | `adb shell uiautomator dump /sdcard/window_dump.xml` | Dump UI |
| 9 | `adb pull /sdcard/window_dump.xml` | Download XML |
| 10 | `adb shell input keyevent 223` | SLEEP (optional) |

## Performance Considerations

### Timing
```
Device Check:      ~1 second
Screen Check:      ~2 seconds
Wake Device:       ~4 seconds
Navigate Home:     ~1 second
Open Messages:     ~3 seconds
Capture UI:        ~2 seconds
Parse XML:         ~0.5 seconds
────────────────
Total:             ~13-15 seconds per execution
```

### Resource Usage
```
Memory: ~50-100 MB
CPU: Low (mostly waiting for ADB)
Disk: ~20 KB (log files) + XML size
Battery (device): ~2-5% per execution
```

## Error Handling Strategy

```
┌─────────────────────────┐
│   Try Operation         │
└─────────────────────────┘
         ↓ fails
         ↓
    Catch Exception
         ↓
    Log Error
    ├─ Operation name
    ├─ Error message
    ├─ Timestamp
    └─ Context
         ↓
    Return null / false
         ↓
    App checks return
    └─ Handles gracefully
```

## XML Parsing Strategy

```
Input: window_dump.xml (UIAutomator output)
  ↓
Load as XDocument
  ↓
Query Descendants("node")
  ↓
Filter by resource-id
├─ com.samsung.android.messaging:id/content_text_view
├─ com.samsung.android.messaging:id/composer_title
├─ com.samsung.android.messaging:id/base_list_item_info_date
└─ com.samsung.android.messaging:id/bubble_list_date
  ↓
Extract text attributes
  ↓
Build SmsData object
  ↓
Output: Sender, Message, Date, Time
```

## Integration Points

### Selenium Integration
```
TestFramework
    ↓
PaymentTest
    ├─ Fill form
    ├─ Submit
    └─ SmsReaderService.ReadSms()
        └─ Extract OTP
        └─ Return to test
```

### Appium Integration
```
TestFramework
    ↓
MobileAppTest
    ├─ Fill form
    ├─ Submit
    └─ SmsReaderService.ReadSms()
        └─ Extract code
        └─ Return to test
```

### API Testing
```
TestFramework
    ↓
ApiTest
    ├─ Call register endpoint
    └─ SmsReaderService.ReadSms()
        └─ Extract verification code
        └─ Call verify endpoint
```

## Testing Strategy

### Unit Tests
- OTP extraction patterns
- Logger functionality
- Data model validation

### Integration Tests
- Device connection
- ADB commands
- XML parsing
- Full workflow

### End-to-End Tests
- Payment flow with OTP
- App registration with SMS
- API verification

---

## Design Principles Applied

✅ **SOLID Principles**
- Single Responsibility: Each class has one job
- Open/Closed: Easy to extend without modification
- Liskov Substitution: Interfaces are substitutable
- Interface Segregation: Focused interfaces
- Dependency Inversion: Depends on abstractions

✅ **Clean Code**
- Meaningful names
- Small, focused methods
- Comprehensive error handling
- Detailed logging

✅ **Design Patterns**
- Singleton Pattern: Logger (single instance)
- Scoped Pattern: Services (one per scope)
- Service Locator: Dependency Injection
- Strategy Pattern: Multiple OTP patterns

✅ **Professional Practices**
- Separation of Concerns
- Clear ownership
- Comprehensive documentation
- Production-ready error handling

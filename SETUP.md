# Setup Guide

## Prerequisites

### 1. Install .NET 8.0 or Higher
- Download from: https://dotnet.microsoft.com/download
- Verify installation:
```bash
dotnet --version
```

### 2. Install Android Debug Bridge (ADB)
- Download Android SDK Platform Tools: https://developer.android.com/studio/releases/platform-tools
- Add to PATH (Windows, Mac, or Linux)
- Verify installation:
```bash
adb version
```

### 3. Enable USB Debugging on Device
1. Go to **Settings → About Phone**
2. Tap **Build Number** 7 times to enable Developer Options
3. Go to **Settings → Developer Options → USB Debugging**
4. Toggle ON

### 4. Connect Device to Computer
```bash
# Connect via USB cable
# Verify connection
adb devices

# Expected output:
# List of attached devices
# emulator-5554          device
```

## Project Setup

### 1. Create Project Directory
```bash
mkdir SamsungSmsReader
cd SamsungSmsReader
```

### 2. Copy All Files
Place these files in the directory:
- `Program.cs`
- `App.cs`
- `SmsReaderService.cs`
- `Logger.cs`
- `SmsData.cs`
- `SamsungSmsReader.csproj`
- `.gitignore`

### 3. Restore Dependencies
```bash
dotnet restore
```

### 4. Build Project
```bash
dotnet build
```

### 5. Run Application
```bash
dotnet run
```

## Dependency Injection Structure

```
Program.cs
    ↓
ConfigureServices
    ↓
┌─────────────────┐
│ Logger (Single) │─────┐
└─────────────────┘     │
                        │
┌─────────────────────────────────────┐
│ SmsReaderService (Scoped)           │
│  - Injected: Logger                 │
└─────────────────────────────────────┘
        ↓
┌─────────────────────────────────────┐
│ App (Scoped)                        │
│  - Injected: SmsReaderService       │
│  - Injected: Logger                 │
└─────────────────────────────────────┘
        ↓
      Run()
```

## Project Structure

```
SamsungSmsReader/
├── Program.cs                      # Entry point with DI setup
├── App.cs                          # Main application logic
├── SmsReaderService.cs            # SMS reading service
├── Logger.cs                       # Logging utility
├── SmsData.cs                      # Data model
├── SamsungSmsReader.csproj        # Project file
├── .gitignore                      # Git ignore rules
├── SETUP.md                        # This file
├── README.md                       # Project documentation
└── bin/
    └── Debug/
        └── net8.0/
            ├── sms_reader_log.txt  # Log output
            ├── latest_sms.txt      # SMS data
            └── window_dump.xml     # UI hierarchy
```

## Troubleshooting

### Device Not Found
```bash
# Check device list
adb devices

# Restart ADB daemon
adb kill-server
adb start-server

# Reconnect USB and try again
```

### USB Debugging Not Showing
1. Enable Developer Mode (tap Build Number 7 times)
2. Go to Developer Options
3. Scroll down to find USB Debugging
4. Disconnect and reconnect USB

### Samsung Messages App Not Found
- Verify Samsung Messages is installed
- Update to latest version from Galaxy Store
- Check resource IDs match your Samsung model

### XML File Not Captured
- Ensure device screen is ON
- Verify Samsung Messages app is visible
- Check device has enough storage space

## First Run Checklist

- [ ] .NET 8.0 installed
- [ ] ADB installed and in PATH
- [ ] USB Debugging enabled
- [ ] Device connected and recognized
- [ ] All source files in project directory
- [ ] Project builds successfully: `dotnet build`
- [ ] Dependencies restored: `dotnet restore`
- [ ] Application runs: `dotnet run`

## Next Steps

1. Read [README.md](README.md) for usage examples
2. Check [USAGE.md](USAGE.md) for integration patterns
3. Review [ARCHITECTURE.md](ARCHITECTURE.md) for technical details

---

**Need Help?**
- Check logs in `sms_reader_log.txt`
- Verify device connection: `adb devices`
- Enable verbose logging in `Logger.cs`

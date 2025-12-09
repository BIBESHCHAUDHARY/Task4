# Setup Instructions for Running the Monkeys App

## Current Status
✅ Project structure is correct  
✅ Code compiles (no syntax errors)  
⚠️ Platform SDKs need to be installed to run

## To Run on macOS (Mac Catalyst)

1. **Install Xcode** from the App Store
2. **Configure Xcode Command Line Tools:**
   ```bash
   sudo xcode-select --switch /Applications/Xcode.app/Contents/Developer
   ```
3. **Accept Xcode License:**
   ```bash
   sudo xcodebuild -license accept
   ```
4. **Run the app:**
   ```bash
   dotnet build -f net8.0-maccatalyst
   dotnet run -f net8.0-maccatalyst
   ```

## To Run on Android

1. **Install Android SDK:**
   - Install Android Studio from https://developer.android.com/studio
   - Or install Android SDK via command line tools
   - Set `ANDROID_HOME` environment variable

2. **Run the app:**
   ```bash
   dotnet build -f net8.0-android
   dotnet run -f net8.0-android
   ```

## To Run on iOS (requires macOS)

1. **Install Xcode** (same as Mac Catalyst)
2. **Run the app:**
   ```bash
   dotnet build -f net8.0-ios
   dotnet run -f net8.0-ios
   ```

## Quick Verification (Code Only)

To verify the code is correct without running:
```bash
# Check for syntax errors
dotnet build --no-restore --verbosity quiet 2>&1 | grep -i error
```

## Alternative: Use Visual Studio or Visual Studio Code

- **Visual Studio for Mac** or **Visual Studio 2022** (with MAUI workload)
- **Visual Studio Code** with C# extension and MAUI extension

These IDEs will help set up the required SDKs automatically.



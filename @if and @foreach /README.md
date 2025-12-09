# Monkeys App - .NET MAUI Blazor

This is a .NET MAUI Blazor application that demonstrates Razor looping and conditional rendering.

## Project Structure

This project uses **.NET MAUI and Blazor Workloads** as requested. The key files are:

- **`MonkeysApp.csproj`** - The project file configured for .NET MAUI Blazor with:
  - `Microsoft.NET.Sdk.Razor` SDK
  - `UseMaui` set to `true`
  - Target frameworks for Android, iOS, and macOS
  - `Microsoft.AspNetCore.Components.WebView.Maui` package reference

- **`Monkeys.razor`** - The main component demonstrating:
  - `@foreach` loop to iterate through the monkeys list
  - `@if` conditional rendering to check if list is empty
  - Nested `@if` to conditionally render images
  - Contains the `List<Monkey>` with the three monkeys (Baboon, Capuchin Monkey, Blue Monkey)

- **`Monkey.cs`** - The model class with Name, Location, and Image properties

- **`MauiProgram.cs`** - Configures the MAUI app with Blazor WebView support

- **`MainPage.xaml`** - The main page that hosts the Blazor WebView

## Features

✅ Uses .NET MAUI Blazor workloads  
✅ Razor component with `@foreach` looping  
✅ Conditional rendering with `@if` statements  
✅ List of monkeys with Name, Location, and Image  
✅ Proper project structure for MAUI Blazor  

## Running the App

1. Ensure you have .NET 8.0 SDK installed
2. Install the MAUI workload: `dotnet workload install maui`
3. Restore packages: `dotnet restore`
4. Run the app: `dotnet build` and then run on your target platform

## Navigation

- `/` - Home page
- `/monkeys` - Monkeys list page (the main component)



# WPF UI Admin Dashboard Template

A minimal but clean admin dashboard starter built with WPF, WPF UI, and MVVM.

## Overview

This project is a .NET 8 desktop template designed as a realistic admin shell.
It includes:

- Main shell window
- Left navigation menu
- Dashboard page with summary cards
- Todo CRUD page with filtering, sorting, and pagination
- Settings page with theme switching

## Tech Stack

- .NET 8
- WPF
- WPF-UI (Lepo)
- CommunityToolkit.Mvvm
- Microsoft.Extensions.Hosting
- Microsoft.Extensions.DependencyInjection

## Implemented Features

### Dashboard

- Total todos
- Completed todos
- Pending todos

### Todo Management

- List all todos
- Add todo
- Edit selected todo
- Toggle complete/incomplete
- Delete selected todo
- Search filter (title/description)
- Status filter (All, Completed, Pending)
- Sorting:
  - Created (Newest first)
  - Created (Oldest first)
  - Title (A-Z)
  - Title (Z-A)
- Pagination:
  - Page size selector
  - Previous/Next buttons
  - Direct page selection

### Settings

- App title input (local)
- Theme selector (Light/Dark)
- Save action (local settings behavior)

## Architecture

- MVVM for page logic
- Minimal code-behind
- Constructor injection for services and viewmodels
- In-memory todo service (no database)

## Project Structure

```text
.
|- App.xaml
|- App.xaml.cs
|- Models/
|  \- TodoItem.cs
|- Services/
|  |- ITodoService.cs
|  \- InMemoryTodoService.cs
|- ViewModels/
|  |- MainWindowViewModel.cs
|  |- DashboardViewModel.cs
|  |- TodoViewModel.cs
|  \- SettingsViewModel.cs
|- Views/
|  |- Windows/
|  |  |- MainWindow.xaml
|  |  \- MainWindow.xaml.cs
|  \- Pages/
|     |- DashboardPage.xaml
|     |- DashboardPage.xaml.cs
|     |- TodoPage.xaml
|     |- TodoPage.xaml.cs
|     |- SettingsPage.xaml
|     \- SettingsPage.xaml.cs
|- Resources/
|  \- ThemeResources.xaml
\- Helpers/
   \- ServiceCollectionExtensions.cs
```

## Getting Started

### Prerequisites

- Windows 10/11
- .NET SDK 8.0+

### Run

```bash
dotnet restore
dotnet build
dotnet run
```

## Notes

- Uses WPF-UI `FluentWindow` and `NavigationView`.
- Window backdrop is configured for Mica.
- No authentication, API, EF Core, CQRS, or Prism are included.

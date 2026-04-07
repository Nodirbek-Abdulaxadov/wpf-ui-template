# Copilot Instructions

You are working on a WPF desktop admin dashboard built with WPF UI and MVVM.

## Goal
Build a minimal but clean starter template for an admin dashboard with:
- Main shell window
- Left navigation menu
- Dashboard page
- Todo CRUD page
- Settings page

## Tech stack
- .NET 8
- WPF
- WPF UI
- CommunityToolkit.Mvvm
- Microsoft.Extensions.DependencyInjection
- Microsoft.Extensions.Hosting

## Architecture rules
- Use MVVM strictly for page logic.
- Keep code-behind minimal.
- Do not place business logic inside XAML.cs files.
- Services must be injected through DI.
- Use an in-memory data service for Todo CRUD.
- No database, no EF Core, no API calls.
- Avoid unnecessary abstractions and overengineering.

## Folder structure
- Models
- Services
- ViewModels
- Views/Windows
- Views/Pages
- Resources
- Helpers

## UI rules
- Use WPF UI components where appropriate.
- Keep the layout simple and production-like.
- Use a left navigation menu and a content frame/page host.
- Keep spacing consistent.
- Avoid decorative complexity.
- Make pages feel like a real admin panel, not a demo gallery.

## Pages
### DashboardPage
- Show simple summary cards:
  - Total todos
  - Completed todos
  - Pending todos

### TodoPage
- Must support:
  - list all todo items
  - add todo
  - edit selected todo
  - mark complete/incomplete
  - delete todo
- Use observable collections and commands.
- The page should be fully MVVM-driven.

### SettingsPage
- Include:
  - app title
  - theme selector or toggle
  - save button
- Settings can be fake/local only for now.

## Coding conventions
- Use `ObservableObject`, `[ObservableProperty]`, and `[RelayCommand]` from CommunityToolkit.Mvvm.
- Prefer simple, readable code over advanced patterns.
- Use constructor injection.
- Write small focused classes.
- Keep XAML readable and not overly nested.
- Use meaningful names.

## Output expectations
When generating code:
- Create complete files
- Keep namespace consistency
- Ensure project compiles
- Do not leave placeholders like "TODO: implement later"
- Do not generate excessive comments
- Do not introduce features outside the requested scope

## Important constraints
- No authentication
- No localization
- No database
- No logging framework unless absolutely needed
- No unit tests unless explicitly requested
- No repository pattern on top of the service layer
- No mediator/CQRS
- No Prism unless explicitly requested

## Preferred implementation style
- Clean starter template
- Minimal components
- Realistic admin dashboard skeleton
- Easy to extend later
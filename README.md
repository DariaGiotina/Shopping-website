# GlamourGlow

GlamourGlow is a full-stack ASP.NET Core shopping website for beauty and cosmetics retail. It includes user authentication, catalog browsing, cart and wishlist support, coupons, order management, and a responsive Razor-based storefront.

## 🚀 Key features

- User registration, login, and role-based profiles
- Product catalog with categories and detail pages
- Shopping cart, wishlist, and coupon functionality
- Profile management and order history
- Seeded demo content for fast setup
- Clean layered architecture with services and repositories

## 🧱 Tech stack

- ASP.NET Core 8.0
- Entity Framework Core
- Razor views and MVC
- C# / .NET
- SQLite local database for development

## 📁 Repository structure

- GlamourGlow/ — main application source code
- GlamourGlow/Controllers/ — MVC controllers
- GlamourGlow/Models/ — domain entities and view models
- GlamourGlow/Services/ — business logic and service classes
- GlamourGlow/Repositories/ — data access abstractions and implementations
- GlamourGlow/Views/ — Razor view templates
- wwwroot/ — static assets, CSS, images, and scripts

## ✅ Local setup

`powershell
cd GlamourGlow
dotnet restore GlamourGlow.csproj
dotnet build GlamourGlow.csproj
dotnet run --project GlamourGlow.csproj
`

## 🔧 Notes

- Build artifacts and local databases are excluded from version control.
- Update ppsettings.Development.json for environment-specific settings.
- Demo users, products, and coupons are seeded automatically.

## 📘 Documentation

- CHANGELOG.md — development history and feature summary
- CONTRIBUTING.md — contribution guidelines
- LICENSE — project license

## 🎯 Project history

This repository history is organized as a clean development timeline spanning February through May, with staged commits for setup, authentication, catalog management, cart & wishlist features, profile flow, and documentation polish.

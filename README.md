# Cafe Shop

A web app for browsing cafe products and placing orders, built on an ASP.NET Core API with Entity Framework Core.

## Features

- Customer registration and login with hashed passwords and JWT
- Product and brand browsing
- Order placement and order history
- Find the closest branches from a latitude and longitude

## Tech stack

C#, .NET 9, ASP.NET Core, Entity Framework Core, SQL Server, Swagger. The built front end is in `wwwroot`.

## Getting started

Set `ConnectionStrings:DefaultConnection` and `AppSettings:Secret` with `dotnet user-secrets` or environment variables, then:

```bash
git clone https://github.com/akirakayaba/cafe-shop.git
cd cafe-shop
dotnet ef database update
dotnet run
```

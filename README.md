# Video Game Catalog

A simple two-page catalogue application for video games built with .NET Core and Angular.

## Project Structure

- **VideoGameCatalog.API** - .NET Core Web API backend with EF Core
- **VideoGameCatalog.Tests** - xUnit test project for backend
- **VideoGameCatalog.Client** - Angular frontend with Bootstrap and ng-bootstrap

## Technologies Used

### Backend
- .NET Core 10.0
- ASP.NET Core Web API
- Entity Framework Core (Code First approach)
- SQL Server (LocalDB)
- xUnit for testing

### Frontend
- Angular (latest)
- Bootstrap 5
- ng-bootstrap
- Angular Router
- Reactive Forms

## Features

- **Browse Page**: Lists all video games in a table with options to add, edit, or delete games
- **Edit Page**: Form to create new games or edit existing ones with validation

## Prerequisites

- [.NET SDK 10.0 or later](https://dotnet.microsoft.com/download)
- [Node.js and npm](https://nodejs.org/)
- [Docker](https://www.docker.com/)
- [Make](https://gnuwin32.sourceforge.net/packages/make.htm)

## Quick Start

**Using Make (if you have make installed):**
```bash
# Complete setup from scratch
make install-tools

# Start SQL server using Docker
make docker-db

# Migrate code-first to DB
make migrate

# Run API
# The API will start on `http://localhost:5000`
make run-api

# Run Client
# The application will be available at `http://localhost:4200`.
make run-client

# Run test
make run-tests
```

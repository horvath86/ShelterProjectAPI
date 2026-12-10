# ShelterProjectsApi

A RESTful ASP.NET Core backend API for a pet adoption platform connecting animal shelters with potential adopters. Built using Clean Architecture principles, CQRS with MediatR, role-based authentication, and cloud media storage via Cloudinary.

## Tech Stack

- **Framework:** .NET 10 / ASP.NET Core Web API
- **Architecture:** Clean Architecture (`Domain`, `Application`, `Persistence`, `ShelterProjectsApi`)
- **Patterns:** CQRS & Mediator Pattern (`MediatR`), Result Pattern (`Result<T>`)
- **Database & ORM:** Entity Framework Core (SQLite / SQL Server)
- **Authentication & Authorization:** ASP.NET Core Identity with Role-Based Access Control (`Shelter`, `Adopter`)
- **Cloud Media Storage:** Cloudinary (`CloudinaryDotNet`)

## Architecture Overview

- **`Domain`:** Core business entities (`Pet`, `AdoptionApplication`, `User`) with zero external dependencies.
- **`Application`:** Business logic organized into `Commands` and `Queries` using MediatR, DTOs, service interfaces (`IPhotoService`), and a unified `Result<T>` wrapper for explicit error handling.
- **`Persistence`:** `AppDbContext`, Entity Framework Core configurations, and database migrations.
- **`ShelterProjectsApi`:** API controllers inheriting from a centralized `BaseApiController`, dependency injection setup, and external service implementations (`PhotoService`).

## Key Features

- **Role-Based Authentication:** Separate workflows and endpoint permissions for `Shelter` and `Adopter` accounts.
- **Pet Management:** Shelters can create, update, delete, and upload photos for pets they own, with strict ownership verification (`403 Forbidden` on unauthorized access).
- **Cloud Photo Uploads:** Integrates Cloudinary to automatically resize/crop uploaded pet images and delete replaced assets using stored `ImagePublicId` references.
- **Adoption Application Lifecycle:**
  - Adopters can submit applications for available pets (preventing duplicate pending applications or applications for already-adopted pets).
  - Adopters can track their submitted applications (`Pending`, `Approved`, `Rejected`).
  - Shelters can review incoming applications for their pets; approving an application automatically marks the pet as adopted and rejects competing pending applications in a single transaction.

## API Endpoints

### Account (`/api/account`)

- `POST /api/account/register` — Register a new user (`Shelter` or `Adopter`)
- `POST /api/account/login` — Authenticate and receive session/token credentials

### Pets (`/api/pets`)

- `GET /api/pets` — List all available pets (supports query filtering)
- `GET /api/pets/{id}` — Retrieve details for a specific pet
- `POST /api/pets` — Create a new pet listing _(Shelter only)_
- `PUT /api/pets/{id}` — Update an owned pet listing _(Shelter only)_
- `DELETE /api/pets/{id}` — Delete an owned pet listing _(Shelter only)_
- `POST /api/pets/{id}/photo` — Upload or replace a pet's photo via Cloudinary _(Shelter only)_

### Applications (`/api/applications`)

- `POST /api/applications` — Submit an adoption application _(Adopter only)_
- `GET /api/applications/my` — View the logged-in adopter's applications _(Adopter only)_
- `GET /api/applications/pet/{petId}` — View all applications for an owned pet _(Shelter only)_
- `PUT /api/applications/{id}/review` — Approve or reject an application _(Shelter only)_

## Local Setup & Configuration

1. **Clone the repository:**

   ```bash
   git clone https://github.com/horvath86/ShelterProjectAPI.git
   cd ShelterProjectAPI
   ```

2. **Configure Cloudinary credentials:**
   Create an `appsettings.Development.json` file inside the `ShelterProjectsApi/` project folder (excluded from Git via `.gitignore`):

   ```json
   {
     "CloudinarySettings": {
       "CloudName": "your-cloud-name",
       "ApiKey": "your-api-key",
       "ApiSecret": "your-api-secret"
     }
   }
   ```

3. **Apply database migrations:**

   ```bash
   dotnet ef database update -p Persistence -s ShelterProjectsApi
   ```

4. **Run the API:**
   ```bash
   dotnet run --project ShelterProjectsApi
   ```

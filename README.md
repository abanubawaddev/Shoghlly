<div align="center">

<img src="https://i.postimg.cc/1XVpNV5p/Picture1.png" alt="Shoghlly banner" width="100%" />

<br/><br/>

<img src="https://i.postimg.cc/j2nzJndv/Picture11.png" alt="Shoghlly icon" width="120" />

# Shoghlly &nbsp;|&nbsp; شغلي

**The marketplace that connects customers with trusted service providers across Egypt.**
Post a job, compare offers, chat, book, and review, all in one place.

<br/>

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-Realtime-0078D4?style=for-the-badge)
![Status](https://img.shields.io/badge/status-graduation%20project-success?style=for-the-badge)

</div>

---

## 📑 Table of Contents

- [About the Project](#-about-the-project)
- [Key Features](#-key-features)
- [Screenshots](#-screenshots)
- [Tech Stack](#-tech-stack)
- [Architecture](#-architecture)
- [Authentication & Security](#-authentication--security)
- [API Overview](#-api-overview)
- [Getting Started](#-getting-started)
- [Demo Accounts](#-demo-accounts)
- [Roadmap](#-roadmap)
- [Team](#-team)
- [License](#-license)

---

## 🎯 About the Project

Finding a reliable plumber, carpenter, or painter usually means asking around and hoping for the best.
**Shoghlly** (شغلي) fixes that. Customers describe what they need and receive offers from verified providers in their area.
They can chat in real time, agree on a price, book the job, and rate the result.
Providers get a professional profile, a portfolio, and a steady stream of relevant job requests.

This repository contains the **backend REST API** that powers the Shoghlly apps.

---

## ✨ Key Features

### 👤 For Customers
- **Post job requests** with a description, budget, preferred date, and photos
- **Receive and compare offers** from providers in the selected governorates
- **Browse and search** service listings by category, city, and price
- **Compare providers** side by side
- **Chat in real time** with providers, and receive price offers directly in the conversation
- **Book and track** a job from agreement to completion, with a full status history
- **Rate providers** after the work is confirmed

### 🛠️ For Service Providers
- **Business profile** as an individual or a company, with a verification badge
- **Service listings** with flexible pricing: fixed, starting from, per unit, or after inspection
- **Portfolio** of previous work with images
- **Service areas** by city, plus an "available now" switch
- **Send, edit, and withdraw offers** on open job requests
- **Manage bookings**: start the work, mark it as done, and get confirmed by the customer

### 🧑‍💼 For Admins and Support
- **Category, governorate, and city management**
- **Reports center** to review and handle user reports
- **Role-based access** for Admin and Support staff

### 🌍 Platform
- **Bilingual content** (Arabic and English) for categories, locations, and notifications
- **In-app notifications** with an unread counter
- **Soft delete** across the data model, so nothing is lost by accident
- **Interactive API documentation** with Scalar

---

## 📸 Screenshots

<div align="center">

| Home | Search | Provider Profile |
|:---:|:---:|:---:|
| <img src="https://i.postimg.cc/4yHzhHN1/Picture9.jpg" width="250" /> | <img src="https://i.postimg.cc/vTxW6xHt/Picture6.png" width="250" /> | <img src="https://i.postimg.cc/T15rW5Yq/Picture7.png" width="250" /> |

| Listing Details | Post a Job Request |
|:---:|:---:|
| <img src="https://i.postimg.cc/fLrcLfZ9/Picture2.png" width="250" /> | <img src="https://i.postimg.cc/50RB0S1w/Picture5.png" width="250" /> |

| Chat | Booking | Reviews |
|:---:|:---:|:---:|
| <img src="https://i.postimg.cc/vBNrBtMQ/Picture4.png" width="250" /> | <img src="https://i.postimg.cc/50RB0S1w/Picture5.png" width="250" /> | <img src="https://i.postimg.cc/vTxW6xHt/Picture6.png" width="250" /> |

</div>

<details>
<summary><b>🔎 API documentation (Scalar)</b></summary>
<br/>

<img src="https://i.postimg.cc/Pf6XCVBQ/scalar.png" alt="Scalar API reference" width="100%" />

</details>

---

## 🧰 Tech Stack

| Layer | Technology |
|---|---|
| **Framework** | ASP.NET Core Web API on **.NET 10** |
| **Language** | C# |
| **Database** | Microsoft SQL Server |
| **ORM** | Entity Framework Core (code first, migrations) |
| **Authentication** | JWT Bearer, email and password, Google Sign-In |
| **Real-time** | SignalR |
| **Validation** | FluentValidation |
| **Mapping** | AutoMapper |
| **API Docs** | OpenAPI + Scalar |

---

## 🏛️ Architecture

The solution follows **Clean Architecture**. Dependencies point inward, so the business rules never depend on frameworks or the database.

```mermaid
flowchart LR
    API["Shoghlly.API<br/>Controllers · Hubs · Middleware"] --> APP
    INFRA["Shoghlly.Infrastructure<br/>EF Core · Repositories · JWT · Storage"] --> APP
    APP["Shoghlly.Application<br/>Services · DTOs · Validators · Interfaces"] --> DOM
    DOM["Shoghlly.Domain<br/>Entities · Enums · Business rules"]
    API --> INFRA
```

```text
src/
├── Shoghlly.Domain/            # Entities, enums, domain exceptions
├── Shoghlly.Application/       # Use cases, DTOs, validators, abstractions
├── Shoghlly.Infrastructure/    # EF Core, repositories, seeding, identity, file storage
└── Shoghlly.API/               # Controllers, SignalR hubs, middleware, startup
```

**Patterns used:** Repository and Unit of Work, dependency injection per module, result objects for expected failures, global exception handling middleware, and a validation filter that runs FluentValidation before every action.

---

## 🔐 Authentication & Security

| Concern | How it is handled |
|---|---|
| **Sign-in** | Email and password, or Google ID token |
| **Sessions** | Signed **JWT** carrying the user id and roles |
| **Passwords** | Hashed with **PBKDF2** (SHA-256, random salt). Plain passwords are never stored |
| **Authorization** | Role-based: `Customer`, `Provider`, `Support`, `Admin` |
| **Ownership checks** | Users can only change their own providers, listings, offers, and bookings |
| **Login errors** | One generic message for a wrong email or a wrong password |
| **Input validation** | FluentValidation on every request body |

> Send the token in the `Authorization` header: `Bearer <your-token>`

---

## 🔌 API Overview

Full interactive documentation is available at **`/scalar`** when the API runs in Development.

| Area | Endpoints |
|---|---|
| **Auth** | `POST /api/auth/register` · `POST /api/auth/login` · `POST /api/auth/google` · `GET /api/auth/me` |
| **Categories** | `GET /api/categories` · `GET /api/categories/{id}` · Admin: create, update, delete |
| **Locations** | `GET /api/locations/governorates` · `GET /api/locations/governorates/{id}/cities` · Admin: manage |
| **Providers** | `POST /api/providers` · `GET /api/providers/mine` · `GET /api/providers/{id}` · portfolio endpoints |
| **Listings** | `POST /api/listings` · `GET /api/listings/{id}` · `GET /api/providers/{id}/listings` |
| **Job Requests** | `POST /api/job-requests` · `GET /api/job-requests/mine` · `GET /api/job-requests/available` |
| **Offers** | `GET /api/job-requests/{id}/offers` · `GET /api/offers/mine` · accept, reject, withdraw |
| **Conversations** | `GET /api/conversations` · `POST /api/conversations` · messages and in-chat offers |
| **Bookings** | `POST /api/bookings` · `GET /api/bookings` · start, complete, confirm, cancel |
| **Reviews** | `POST /api/reviews` · `GET /api/reviews/provider/{id}` · `GET /api/reviews/booking/{id}` |
| **Notifications** | `GET /api/notifications` · `GET /api/notifications/unread-count` · mark as read |
| **Reports** | `POST /api/reports` · Admin and Support: list and handle |
| **Search & Compare** | `GET /api/search` · `GET /api/compare` |

### Booking lifecycle

```mermaid
stateDiagram-v2
    [*] --> Agreed: Customer accepts an offer
    Agreed --> InProgress: Provider starts
    Agreed --> Cancelled: Either side cancels
    InProgress --> InProgress: Provider marks work as done
    InProgress --> Completed: Customer confirms
    Completed --> [*]
    Cancelled --> [*]
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, or a full instance)
- Visual Studio 2022+ or any editor with the .NET CLI

### 1. Clone the repository

```bash
git clone https://github.com/abanubawaddev/Shoghlly.git
cd Shoghlly
```

### 2. Configure the application

Edit `src/Shoghlly.API/appsettings.Development.json` (or use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets)):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ShoghllyDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "REPLACE_WITH_A_LONG_RANDOM_SECRET_AT_LEAST_32_CHARACTERS",
    "Issuer": "Shoghlly",
    "Audience": "ShoghllyClients",
    "ExpiryMinutes": 1440
  },
  "Google": {
    "ClientIds": [ "YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com" ]
  }
}
```

> ⚠️ Never commit real secrets. Keep the JWT key and the Google client ID in user secrets or environment variables.

### 3. Run the API

```bash
dotnet run --project src/Shoghlly.API --launch-profile https
```

In Development the app **applies the migrations and seeds the database automatically**: roles, governorates, cities, categories, and demo data.

### 4. Open the docs

```text
https://localhost:7008/scalar
```

### Adding a migration (optional)

```bash
dotnet ef migrations add MigrationName --project src/Shoghlly.Infrastructure --startup-project src/Shoghlly.API
```

---

## 🧪 Demo Accounts

Created automatically in **Development** only. All accounts use the password **`Demo@12345`**.

| Email | Role | Use it to |
|---|---|---|
| `customer@demo.com` | Customer | Post requests, book, chat, review |
| `provider@demo.com` | Provider | Send offers, manage the plumber's bookings |
| `provider2@demo.com` | Provider | Manage the carpenter's listings and bookings |
| `support@demo.com` | Support | Review and handle reports |
| `admin@demo.com` | Admin | Manage categories and locations |

**Quick test:** sign in with `POST /api/auth/login`, copy the `token`, then send it as `Authorization: Bearer <token>`.

---

## 🗺️ Roadmap

- [x] Clean Architecture solution with four layers
- [x] Email and password plus Google authentication
- [x] Job requests, offers, and bookings
- [x] Real-time chat and notifications
- [x] Reviews and provider ratings
- [ ] Refresh tokens with rotation
- [ ] Online payments and platform commission
- [ ] Email and phone verification
- [ ] Unit and integration tests
- [ ] Docker support and CI/CD pipeline
- [ ] Push notifications

---

## 👥 Team

| | Name | Role | Links |
|:---:|---|---|---|
| <img src="https://i.postimg.cc/3RxM7YJd/IMG-20260417-WA0001-jpg.jpg" width="60" /> | **Abanub Awad Adel** | Team Leader | [GitHub](https://github.com/abanubawaddev) · [LinkedIn](https://www.linkedin.com/in/apanop-awad/) |
| <img src="https://i.postimg.cc/rmDkxq6B/Essam.jpg" width="60" /> | **Essam Makram Malak** | MEMBER | [GitHub](https://github.com/ESSAMMAKRAM) · [LinkedIn](https://www.linkedin.com/in/essam-makram-malak-83483a445/ar) |
| <img src="https://i.postimg.cc/JnsLZRVw/Mohra.jpg" width="60" /> | **Mohrail Ezzat Basta** | MEMBER | [GitHub](https://github.com/mohrailbasta2004-dotcom) · [LinkedIn](https://www.linkedin.com/in/mohrail-ezzat-762994394?utm_source=share_via&utm_content=profile&utm_medium=member_ios) |

---

## 📄 License

Distributed under the **MIT License**. See [`LICENSE`](Soon) for more information.

<div align="center">

<br/>

**Built with ❤️ in Egypt**

⭐ If you like this project, give it a star!

</div>

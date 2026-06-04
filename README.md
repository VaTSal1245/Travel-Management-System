# Travel Management System

A full-stack Travel Management System built using ASP.NET Core Web API, Angular, Entity Framework Core, SQL Server, JWT Authentication, and role-based access control.

## Tech Stack

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=jsonwebtokens&logoColor=white)
![REST API](https://img.shields.io/badge/REST%20API-02569B?style=for-the-badge&logo=swagger&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![Git](https://img.shields.io/badge/Git-F05032?style=for-the-badge&logo=git&logoColor=white)
![GitHub](https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github&logoColor=white)
## Project Overview

This system helps organizations manage employee travel requests, approvals, itineraries, expenses, reimbursements, and audit logs in one centralized platform.

## Tech Stack

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- BCrypt password hashing
- 3-tier architecture

### Frontend
- Angular
- TypeScript
- Standalone Components
- Route Guards
- HTTP Interceptor
- Responsive UI

## Main Features

- Employee login and role-based dashboard
- Travel request creation
- Manager approval workflow
- Finance approval workflow
- Itinerary management
- Expense submission with proof upload
- Reimbursement processing
- Audit log tracking
- Admin user and department management

## Roles

- Admin
- Employee
- Manager
- Finance

## Project Structure

```txt
project/
├── TMS/             # ASP.NET Core backend
├── TMS-Frontend/    # Angular frontend
├── README.md
└── .gitignore
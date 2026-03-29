# Real-Estate.Web API

A robust and secure **Real Estate RESTful API** built with **ASP.NET Core** for managing property listings, authentication, installment plans, and admin approval workflows.

This project simulates a real-world real estate platform where users can register, browse approved properties, create their own listings, upload property images, define installment plans, and manage their accounts, while admins can review and approve pending properties.

---

## Features

### Authentication
- User registration
- User login
- Check if email already exists
- Get current logged-in user
- Forgot password
- Reset password
- JWT Bearer authentication

### Properties
- Get all approved properties
- Get property details by ID
- Get current user’s own properties
- Create new property listing
- Upload main image and additional images
- Update existing property
- Create installment plans for properties
- Update installment plans
- Get all installment plans for a specific property
- Filter properties by:
  - Search
  - Price range
  - Area range
  - Down payment
  - Monthly payment
  - Property type
  - Finish type
  - Operation type
  - Payment option

### Super Admin
- Get all properties
- Get all pending properties
- Approve / reject properties

---

## Tech Stack

- **ASP.NET Core Web API**
- **C#**
- **Entity Framework Core**
- **SQL Server**
- **JWT Authentication**
- **Swagger / OpenAPI**
- **Multipart Form Data** for image uploads

---

## Project Overview

The goal of this project is to build a scalable backend for a real estate platform where users can publish and manage property listings with detailed information such as:

- Title and description
- Property type
- Location (city and area)
- Number of rooms
- Area
- Finish type
- Operation type (Sale / Rent)
- Payment option (Cash / Installments / Both)
- Cash sale price or rent price
- Main and additional images
- Installment plans

The project also includes an admin workflow to manage listing approval before properties become visible publicly.

---

## API Modules

- **Authentication**
- **Properties**
- **SuperAdmin**
- **WeatherForecast** *(default test controller)*

---

## Supported Property Features

The API supports multiple real estate use cases such as:

- Residential properties
- Commercial properties
- Land and buildings
- Rental and sale operations
- Cash and installment-based payments

Examples of supported property types include:

- Apartment
- Villa
- Duplex
- Penthouse
- Chalet
- Studio
- Office
- Clinic
- Retail
- Pharmacy
- Land
- Warehouse
- Garage

---

## Property Workflow

1. User registers or logs in
2. User creates a property listing
3. User uploads property images
4. User optionally adds installment plans
5. Property enters review / pending state
6. Super admin reviews and approves or rejects the listing
7. Approved properties become available for public browsing

---

## Authentication

This project uses **JWT Bearer Token Authentication**.

To access protected endpoints:

1. Login or register
2. Copy the returned token
3. Open Swagger
4. Click **Authorize**
5. Enter the token in the following format:

```text
Bearer YOUR_TOKEN_HERE

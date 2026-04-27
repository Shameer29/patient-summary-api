# Patient Summary API

## Overview

This project is a simple ASP.NET Core Web API built in C#.

It provides an endpoint to retrieve patient details using a patient ID.  
The application uses an in-memory data source with sample patient records, so no database setup is required.

---

## Features

- Retrieve patient details by ID  
- Returns correct HTTP status codes  
- Handles missing patients with `404 Not Found`  
- Clean and maintainable project structure  
- No database configuration required  

---

## Technologies Used

- .NET  
- ASP.NET Core Web API  
- C#  

---

## Project Structure

```text
Controllers/
Data/
Models/
Program.cs
PatientSummaryApi.csproj
README.md
.gitignore
```

---

## How to Run the Project

### 1. Clone the repository

```bash
git clone https://github.com/Shameer29/patient-summary-api-main.git
cd patient-summary-api-main
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Run the application

```bash
dotnet run
```

---

## API Endpoint

### Get Patient by ID

```http
GET /api/patients/{id}
```

### Example Request

```http
GET /api/patients/1
```

### Example Successful Response

```json
{
  "id": 1,
  "nhsNumber": "1111111111",
  "name": "Shameer Basheer",
  "dateOfBirth": "2000-05-10T00:00:00",
  "gpPractice": "Liverpool Central GP"
}
```

---

## Not Found Example

### Request

```http
GET /api/patients/99
```

### Response

```json
{
  "message": "Patient with ID 99 was not found."
}
```

Status Code:

```text
404 Not Found
```

---

## Sample Data

The project contains 5 sample patients stored in memory.

---

## Notes

This project was created as a demonstration of building a REST API in .NET with clean code structure and sensible error handling.

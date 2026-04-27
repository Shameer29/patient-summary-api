# Patient Summary API

## Overview

This project is a simple ASP.NET Core Web API built in C#.

It provides an endpoint to retrieve a patient summary using a patient ID.  
The application uses an in-memory data source with sample patient records, so no database setup is required.

---

## Features

- Retrieve patient details by ID  
- Returns correct HTTP responses  
- Handles missing patients with `404 Not Found`  
- Clean and easy-to-read structure  
- No external database required  

---

## Technologies Used

- .NET  
- ASP.NET Core Web API  
- C#  

---

## Project Structure

```text
PatientSummaryApi
│── Controllers
│   └── PatientsController.cs
│── Data
│   └── PatientRepository.cs
│── Models
│   └── Patient.cs
│── Program.cs
│── PatientSummaryApi.csproj
```

---

## How to Run the Project

### 1. Open terminal in the project folder

```bash
cd PatientSummaryApi
```

### 2. Restore packages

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

The application includes 5 sample patients stored in memory.

---

## Notes

This project was created as a simple demonstration of building a REST API in .NET with clean structure and sensible error handling.

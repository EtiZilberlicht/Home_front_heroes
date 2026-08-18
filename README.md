# VolunLink: Community Volunteer Dispatch & Management System

VolunLink is a multi-tier .NET desktop application designed to streamline community volunteering. The platform facilitates the management of help requests (calls) and coordinates local volunteers to fulfill tasks based on geographical proximity, availability, and specific skill matching.

---

## 🚀 Key Features

* **Volunteer Management:** Register volunteers, manage roles, and track active statuses and addresses.
* **Call Dispatching:** Create and categorize assistance requests (such as cooking, shopping, laundry, and transportation).
* **Smart Matching:** Computes distances and coordinates between volunteers and assistance requests using geocoding.
* **Background Simulation:** Includes a real-time background simulation engine that automates volunteer assignment states and time-progression.
* **WPF Desktop UI:** A responsive desktop presentation layer built with Windows Presentation Foundation (WPF).
* **XML Persistence:** Relational XML data access layer (DAL) with automated serializations, file-sharing safety locks, and retry mechanisms.

---

## 📁 Project Architecture

The project is structured according to clean architecture guidelines with a strict multi-tier design:

* **`PL` (Presentation Layer):** A WPF application hosting UI windows, converters, and logic-behind controls.
* **`BL` (Business Logic Layer):** Manages matching algorithms, simulation flows, coordinates calculations, and notifications.
* **`DalFacade` / `DalXml` / `DalList` (Data Access Layer):** Abstract database access facade with dual implementations: memory-resident lists (`DalList`) and XML file serialization (`DalXml`).

---

## 🛠️ Getting Started

### Prerequisites
* **.NET 8.0 SDK / .NET 9.0 SDK** or later.
* Windows OS (required for running WPF GUI).

### Run the Application

#### Option A: Using Visual Studio (Recommended)
1. Open the solution file `dotNet5785_6769_1782.sln` in Visual Studio.
2. In the **Solution Explorer**, right-click the **PL** project and select **Set as Startup Project**.
3. Press **F5** or click the **Start** button to run.

#### Option B: Using the CLI Terminal
Open your terminal in the repository root and run:
```bash
dotnet run --project PL\PL.csproj
```

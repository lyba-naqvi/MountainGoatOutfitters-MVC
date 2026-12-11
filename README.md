# Mountain Goat Outfitters

Mountain Goat Outfitters is an ASP.NET Core MVC web application developed for an outdoor retail business. The project demonstrates the use of C#, MVC architecture, Entity Framework Core, and SQLite to build a database-driven website.

## Project Overview

The application includes pages for viewing store information, items, employees, and sales reports. It uses Entity Framework Core to connect the application to a SQLite database.

## Features

- **Home Page:** Main landing page for the website.
- **Items List:** Displays item information.
- **Employee List:** Displays employee information.
- **Sales Report:** Provides a page for viewing sales information.
- **Database Integration:** Uses Entity Framework Core and SQLite.
- **Sample Data:** Includes seeded data for the application.

## Technologies Used

- C#
- ASP.NET Core MVC
- .NET 8
- Entity Framework Core
- SQLite
- HTML
- CSS
- Bootstrap
- JavaScript

## Application Screenshots

### Home Page
![Home Page](screenshots/home.png)

### Items List
![Items List](screenshots/items-list.png)

### Employee List
![Employee List](screenshots/employee-list.png)

### Employee Edit
![Employee Edit](screenshots/employee-edit.png)

### Employee Delete
![Employee Delete](screenshots/employee-delete.png)

### Sales Report
![Sales Report](screenshots/sales-report.png)

## Running the Project Locally

### Requirements

- .NET 8 SDK
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/lybeast/MountainGoatOutfitters-MVC.git
```

### 2. Open the Project Folder

```bash
cd MountainGoatOutfitters-MVC
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Create the Database

Run the following command to apply the Entity Framework Core migrations and create the SQLite database:

```bash
dotnet ef database update
```

If the Entity Framework command is not installed, install it using:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

### 5. Run the Application

```bash
dotnet run --urls "http://localhost:44322"
```

Open your browser and visit:

http://localhost:44322/

## Database

This project uses SQLite for database storage. The database file is created locally when the migrations are applied and is excluded from the GitHub repository.

## Author

Lyba Naqvi

# Lurnyx - Knowledge Site

This project is the primary codebase for the Lurnyx application, originally based on the ASI Bridge/JumpStart Program BaseCode. This guide provides instructions for setting up and running the project.

---

## Prerequisites

Before you begin, ensure you have the following installed:

- .NET 6.0 SDK
- Visual Studio 2022 or Visual Studio Code
- Docker and Docker Compose (for non-Windows users)

---

## Installation and First-Time Setup

Follow these steps in order to get the project running on your local machine.

### 1. Rename the Project

The first and most important step is to rename the solution from the generic `ASI.Basecode` template to `Lurnyx`. We have an automated script for this.

> **Note for Linux/macOS users:** You may need to make the script executable first by running `chmod +x rename_project.sh`.

From the root directory of the project, run the script:

```bash
./rename_project.sh
```

This will rename all projects, files, and namespaces automatically.

### 2. Database Setup

#### For Windows Users (with Visual Studio)

Your local SQL Server Express (LocalDB) instance that comes with Visual Studio should work out of the box. Proceed to the next step.

#### For Linux, macOS, and Docker Users

1.  Make sure Docker and Docker Compose are installed on your system.
2.  There is a `docker-compose.yml` file in the project's root directory. Open it and set a strong `SA_PASSWORD`.
3.  Open a terminal in the root directory and start the database container:
    ```bash
    docker compose up -d
    ```
    This will download and start a SQL Server instance running in the background.

### 3. Configure the Database Connection

Open the file `Lurnyx.WebApp/appsettings.json` and modify the `DefaultConnection` string to point to your SQL server instance.

**For Docker users, the connection string should look like this:**

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=LurnyxDB;User Id=sa;Password=YOUR_STRONG_PASSWORD_HERE;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

> **Important:** Replace `YOUR_STRONG_PASSWORD_HERE` with the `SA_PASSWORD` you set in the `docker-compose.yml` file.

### 4. Apply Database Migrations

Once the database is running and the connection string is set, you need to create the database schema.

1.  **Install EF Core Tools Locally:** The project requires a specific version of the Entity Framework tools. Open a terminal in the root directory and run these commands to install it locally for the project:

    ```bash
    dotnet new tool-manifest
    dotnet tool install dotnet-ef --version 6.0.25
    ```

2.  **Create the First Migration:** This command generates the initial database schema from your C# models.

    ```bash
    dotnet ef migrations add InitialCreate --project Lurnyx.Data --startup-project Lurnyx.WebApp
    ```

3.  **Update the Database:** This command applies the migration to your database, creating the tables.
    ```bash
    dotnet ef database update --project Lurnyx.Data --startup-project Lurnyx.WebApp
    ```

### 5. Restore Dependencies

Open a terminal in the root directory and run the `dotnet restore` command. This will download all the necessary packages for the solution.

```bash
dotnet restore
```

### 6. Run the Application

#### For Visual Studio Users

1.  Open the `Lurnyx.sln` file in Visual Studio 2022.
2.  In the Solution Explorer, right-click the **`Lurnyx.WebApp`** project and select "Set as Startup Project".
3.  Press `F5` or the Run button to build and launch the application.

#### For Visual Studio Code Users

1.  Open the root `lurnyx` folder in VS Code.
2.  Install the recommended **C# Dev Kit** extension if prompted.
3.  Go to the **Run and Debug** view (`Ctrl+Shift+D`).
4.  A pre-configured launch profile named **"Lurnyx: Launch Web App"** should be available in the dropdown.
5.  Press the green play button or `F5` to build and launch the application.

---

## Code Structure

The solution is divided into four main projects, promoting a clean separation of concerns.

- **`Lurnyx.Data`**
  - This project contains the repositories, database context (`LurnyxDbContext`), and other logic that interacts directly with the database. Repositories should only be used for data processing (CRUD operations).
- **`Lurnyx.Resources`**
  - A dedicated project for storing messages, labels, and other resources used by the website. It serves as a centralized location for managing static content and localization strings.
- **`Lurnyx.Services`**
  - This project contains the core business logic. It processes data and performs operations before sending data to or receiving it from the `Lurnyx.Data` repositories.
- **`Lurnyx.WebApp`**
  - This is the main ASP.NET Core MVC project, containing the `Controllers` and `Views`. The controllers should be lightweight, acting as a bridge between the user interface and the `Lurnyx.Services` layer. All complex business logic should be delegated to the service layer.

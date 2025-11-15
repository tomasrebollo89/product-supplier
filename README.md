## Product Supplier - API Design

## Overview

This API is meant to return products to perform products comparision.

## Endpoints

It exposes two endpoints, products/GetById and products/GetByIds:
- GetById: retrieves a single product by the id provided. The use case of this is when the user is already comparing and wants to add one more product.
- GetByIds: returns a list of products by the specified ids. The use case of this endpoint is to show the initial comparision between different products.
This api is also accesible using Swagger.

## Architecture

This API utilizes Clean Architecture (for more information please refer to https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) because it helps to maintain code cleaner and both single responsability and dependency inversion principles.
This solution is divided in two folders:
- src: is where the application lives. It's also divided in:
    - API: Entry point.
    - Infrastructure: all the plugins and tools that implements logic, for example, data access logic.
    - Application: responsible for exposing methods to manipulate and access domain. It manipulates data by using DTOs, this helps the project adhere to the Single Responsibility and Open/Closed principles.
    - Domain: core business logic and data persistence interfaces.
- tests: is where the unit tests live.

## Exception Handling

Global exception handling allows the developer to avoid handling exception types in controllers, keeping code cleaner.

## Persistence

A json text file was used as in memory database. When application loads, the database loads only one time as singleton dictionary, this is meant to reduce overhead when accesing data and find entities faster by using a dictionary which is one of the fastests structures for data access.

## Disclaimer

I only added unit tests for the classes that expose public methods because I don't have much time to reach 100% test coverage. Some classes don't have their corresponding unit tests such as Product or Dependency Injection, but they should do, even though those are simple tests.
Also, I used an AI tool in order to help me to create unit tests.

## How to run

🛠️ 1. Install the .NET SDK
The .NET Software Development Kit (SDK) is essential. It includes the runtime environment to execute the code and the tools (like dotnet build and dotnet run) needed to compile and manage the project.

Download the SDK: https://dotnet.microsoft.com/es-es/download/dotnet/8.0

Install: Download and install the latest LTS (Long-Term Support) version of the SDK compatible with the solution's target framework, in this case .NET 8.0

Verify: Open your terminal or command prompt and run:

dotnet --version

You should see the installed SDK version number (e.g., 8.0.200).

💻 2. Obtain the Solution Source Code
You need the complete source code files (.csproj, .sln, .cs files, etc.) for the project.

Clone or Download:

If using Git: Clone the repository to your machine using the project's URL.

git clone https://git-rba.hackerrank.com/git/15e93b5d-6a04-4b51-9662-d80cdf477ae0-v2

Navigate: Change your directory in the terminal to the main solution folder (where the .sln file is located).

📦 3. Restore Dependencies
The solution depends on external libraries (NuGet packages). The dotnet restore command downloads all necessary packages defined in the project files (.csproj).

Run the restore command:

dotnet restore

This step requires an internet connection.

⚙️ 4. Build the Solution
The dotnet build command compiles the source code into executable files.

Run the build command:

dotnet build

If the build is successful, you will see a message confirming the Build Succeeded. If there are errors (compilation issues, missing files), they must be fixed before proceeding.

🚀 5. Run the Project
You can use dotnet run for simple execution, or dotnet watch run for development where the app automatically restarts when code changes.

A. Simple Execution (Console/API)
Execute the project directly from the solution folder:

dotnet run

B. Running a Web Application (ASP.NET Core API)
If it's an ASP.NET Core API, dotnet run will start the web server (Kestrel) and typically output the local addresses (e.g., http://localhost:5000 or https://localhost:7001).

Look for the output URLs in the terminal.

Open your browser or API client (like Postman) and navigate to the provided address to interact with the running application.
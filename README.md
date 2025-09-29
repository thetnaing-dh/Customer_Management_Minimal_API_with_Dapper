# Customer Management API - Minimal API with Dapper
A lightweight and efficient Customer Management API built with ASP.NET Core Minimal API and Dapper for database operations.

## 🚀 Features
* RESTful API with CRUD operations
* Soft Delete functionality
* Dapper for high-performance database operations
* Swagger/OpenAPI documentation
* Minimal API architecture for clean code
* SQL Server database integration

## 📋 API Endpoints
* GET	/Customer	- Get all active customers	
* POST /Customer - Create a new customer	
* PUT	/Customer/{id} - Update an existing customer	
* DELETE /Customer/{id}	- Soft delete a customer
  
## 🗂️ Project Structure
        text
        MinimalAPI_DapperCRUD/
        ├── Program.cs                 # Application entry point
        ├── GlobalUsings.cs           # Global using directives
        ├── Services/
        │   └── DapperService.cs      # Database service layer
        ├── Models/
        │   └── Customer/
        │       ├── CustomerReqModel.cs # Request model
        │       └── CustomerResModel.cs # Response model
        └── EndPoints/
            └── Customer/
                └── CustomerEndPoint.cs # API endpoints

## 🛠️ Technologies Used
* ASP.NET Core 8 - Web framework
* Dapper - Micro-ORM for data access
* SQL Server - Database
* Swagger - API documentation
* Minimal APIs - Lightweight API design

## 📦 Models
### CustomerReqModel (Request)
        csharp
        public class CustomerReqModel
        {
            public string Name { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
        }
### CustomerResModel (Response)
        csharp
        public class CustomerResModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;
            public bool DeleteFlag { get; set; }
        }
## 🗄️ Database Schema
        sql
        CREATE TABLE Tbl_Customer (
            Id INT PRIMARY KEY IDENTITY(1,1),
            Name NVARCHAR(100) NOT NULL,
            Phone NVARCHAR(20),
            Address NVARCHAR(255),
            DeleteFlag BIT DEFAULT 0
        );
## ⚙️ Setup Instructions
### Prerequisites
* .NET 8.0
* SQL Server
* Visual Studio 2022 or VS Code

### Installation
1. Clone the repository

        bash
        git clone https://github.com/thetnaing-dh/Customer_Management_Minimal_API_with_Dapper/tree/master
        cd MinimalAPI_DapperCRUD
2. Database Setup
* Create a database named CustomerDB
* Update connection string in CustomerEndPoint.cs:
  
        csharp
        private static readonly string _connectionString = "Your-Connection-String-Here";
3. Run the application

        bash
        dotnet run
4. Access Swagger UI
* Navigate to https://localhost:7000/swagger (or your configured port)

## 🔧 Configuration
### Connection String
Update the connection string in CustomerEndPoint.cs:

        csharp
        private static readonly string _connectionString = "Server=.;Database=CustomerDB;User Id=sa;Password=your_password;TrustServerCertificate=True;";

### Development vs Production
* Swagger is enabled only in Development environment
* HTTPS redirection is enabled by default

## 📝 API Usage Examples
### Get All Customers
        http
        GET /Customer
### Create Customer
        http
        POST /Customer
        Content-Type: application/json
        
        {
            "name": "U Ko Ko Aung",
            "phone": "123-456-7890",
            "address": "123 Yan King St"
        }
### Update Customer
        http
        PUT /Customer/1
        Content-Type: application/json
        
        {
            "name": "U Ko Ko Aung",
            "phone": "098-765-4321",
            "address": "456 La Thar St"
        }
### Delete Customer
        http
        DELETE /Customer/1
## 🎯 Key Features Implementation
### Dapper Service
* Generic query methods for reusability
* Proper connection disposal
* Parameterized queries for security

### Error Handling
* Proper validation checks
* Meaningful error messages
* Soft delete implementation

### Security
* Parameterized queries to prevent SQL injection
* HTTPS redirection
* Input validation

## 🤝 Contributing
* Fork the project
* Create your feature branch (git checkout -b feature/AmazingFeature)
* Commit your changes (git commit -m 'Add some AmazingFeature')
* Push to the branch (git push origin feature/AmazingFeature)
* Open a Pull Request

## 📄 License
This project is licensed under the MIT License.

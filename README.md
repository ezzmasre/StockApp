# 📈 Stock Portfolio Management API

A robust RESTful API built with ASP.NET Core that enables users to manage stock portfolios, track investments, and engage with a community through comments and reviews.

## ✨ Features

### 🔐 Authentication & Authorization
- **JWT-based authentication** for secure access
- **Role-based authorization** (Admin/User roles)
- User registration and login endpoints
- Identity management with ASP.NET Core Identity

### 📊 Stock Management
- Create, read, update, and delete stock entries
- Filter stocks by symbol and company name
- Track stock details including:
  - Company name and symbol
  - Market capitalization
  - Purchase price
  - Last dividend
  - Industry classification

### 💼 Portfolio Management
- Personal portfolio tracking for authenticated users
- Many-to-many relationship between users and stocks
- View all stocks in your portfolio

### 💬 Comment System
- Add comments and reviews to stocks
- Full CRUD operations on comments
- Associate comments with specific stocks

## 🛠️ Tech Stack

- **Framework:** ASP.NET Core Web API
- **Database:** Entity Framework Core with SQL Server
- **Authentication:** ASP.NET Core Identity + JWT
- **Architecture:** Repository Pattern
- **Language:** C# 

## 📁 Project Structure

```
api/
├── Controllers/
│   ├── Accountcontroller.cs      # Authentication endpoints
│   ├── Appuserstockcontrollers.cs # Portfolio management
│   ├── commentcontrollers.cs     # Comment operations
│   └── stuckController.cs        # Stock CRUD operations
├── Repositories/
│   ├── stockRepostery.cs         # Stock data access
│   ├── commentrepostry.cs        # Comment data access
│   └── profilesrepostry.cs       # Portfolio data access
├── Models/
│   ├── Appuser.cs                # User entity
│   ├── Stock.cs                  # Stock entity
│   ├── Comment.cs                # Comment entity
│   └── appuserstock.cs           # Join table for many-to-many
├── DTOs/                         # Data Transfer Objects
├── Interfaces/                   # Repository interfaces
├── Mappers/                      # Entity-DTO mapping
└── Data/
    └── Applectiondbcontext.cs    # Database context
```

## 🚀 Getting Started

### Prerequisites

- .NET 6.0 or higher
- SQL Server
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/stock-portfolio-api.git
   cd stock-portfolio-api
   ```

2. **Update connection string**
   
   Edit `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "your-connection-string-here"
     }
   }
   ```

3. **Run migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

## 📚 API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/account/register` | Register new user | ❌ |
| POST | `/api/account/login` | Login user | ❌ |

**Register Request Body:**
```json
{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePass123!"
}
```

**Login Request Body:**
```json
{
  "username": "john_doe",
  "password": "SecurePass123!"
}
```

### Stock Management

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/stock` | Get all stocks | ❌ |
| GET | `/api/stock/{id}` | Get stock by ID | ❌ |
| GET | `/api/stock/filter?symbol={symbol}&name={name}` | Filter stocks | ❌ |
| POST | `/api/stock` | Create new stock | ✅ |
| PUT | `/api/stock/{id}` | Update stock | ✅ |
| DELETE | `/api/stock/{id}` | Delete stock | ✅ |

**Create Stock Request:**
```json
{
  "symbol": "AAPL",
  "companyname": "Apple Inc.",
  "purchase": 150.50,
  "lastdiv": 0.92,
  "industry": "Technology",
  "marketcap": 2500000000000
}
```

### Portfolio Management

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/portfolio` | Get user's portfolio | ✅ |

### Comments

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/comment` | Get all comments | ❌ |
| GET | `/api/comment/{id}` | Get comment by ID | ❌ |
| POST | `/api/comment/{stockId}` | Add comment to stock | ✅ |
| PUT | `/api/comment/{id}` | Update comment | ✅ |
| DELETE | `/api/comment/{id}` | Delete comment | ✅ |

**Create Comment Request:**
```json
{
  "title": "Great Investment!",
  "content": "This stock has shown consistent growth over the past year."
}
```

## 🔒 Authentication

This API uses JWT (JSON Web Tokens) for authentication. After successful login/registration, you'll receive a token:

```json
{
  "username": "john_doe",
  "email": "john@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

Include this token in the Authorization header for protected endpoints:
```
Authorization: Bearer your-jwt-token-here
```

## 🗃️ Database Schema

### Key Relationships

- **Appuser ↔ Stock** (Many-to-Many via `appuserstock`)
- **Stock ↔ Comment** (One-to-Many)
- Uses ASP.NET Identity for user management

### Seeded Roles

- **Admin** - Full system access
- **User** - Standard user permissions

## 🎯 Key Features Explained

### Repository Pattern
The application uses the repository pattern to abstract data access logic, making the code more maintainable and testable.

### DTOs (Data Transfer Objects)
Separate DTOs for requests and responses ensure clean API contracts and protect sensitive data.

### Query Filtering
Built-in filtering capabilities allow clients to search stocks by symbol or company name efficiently.

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👨‍💻 Author

Your Name - [@yourhandle](https://twitter.com/yourhandle)

Project Link: [https://github.com/yourusername/stock-portfolio-api](https://github.com/yourusername/stock-portfolio-api)

## 🙏 Acknowledgments

- ASP.NET Core team for the excellent framework
- Entity Framework Core for seamless database operations
- The open-source community

---

⭐ **If you find this project useful, please consider giving it a star!** ⭐

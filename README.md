# ClothShop — Inventory & Order Management System

**ClothShop** is an enterprise-grade ASP.NET MVC application designed for professional clothing inventory and order management. Built using C#, ASP.NET MVC 5, Entity Framework 6 Code First, and a fully customized Bootstrap 5 UI.

> ⚠️ **Platform Note:** This project targets **.NET Framework 4.8** and requires **Windows** (or a Windows VM). It is not compatible with Linux or macOS without significant changes.

---

## 🚀 Features

- **Premium UI** — Polished, fully responsive interface built with custom CSS, Bootstrap 5, FontAwesome 6, and Google Fonts (Inter). Features vibrant cards, consistent button styling, and unified grid layouts.
- **Product & Inventory Management** — Upload product images, track unit prices, set stock alerts, and define product metrics (e.g., pieces, yards).
- **Categorization** — Organize products with dynamic custom categories (e.g., Mens Wear, Ladies Wear, Kids).
- **Order Processing** — AJAX-powered "Place Order" screen with multi-product selection, real-time total calculations, and detailed line-item tracking.
- **Authentication & Role Management** — Secure registration and login via ASP.NET Identity. Supports dynamic role creation (Admin, User, etc.) with a fine-grained **Permission Matrix** to control view/create/edit/delete access per controller per role.
- **Security** — CSRF protection via `[ValidateAntiForgeryToken]`, password hashing, authorization wrappers, and SQL-injection-safe queries through Entity Framework.

---

## 💻 Tech Stack

| Layer | Technology |
|---|---|
| Backend | C#, ASP.NET MVC 5, .NET Framework 4.8 |
| ORM / Database | Entity Framework 6 (Code First), SQL Server / LocalDB |
| Authentication | ASP.NET Identity |
| Frontend | HTML5, CSS3, JavaScript, jQuery, AJAX |
| UI Framework | Bootstrap 5, FontAwesome 6, Google Fonts (Inter) |

---

## ⚙️ Running Locally

### Prerequisites

- Windows OS
- Visual Studio 2019 or 2022
- SQL Server or SQL Server LocalDB

### Steps

1. **Clone the repository:**
   ```bash
   git clone https://github.com/moinuddin-alam/ClothShop.git
   cd ClothShop
   ```

2. **Open the solution:**
   Open `MVC_CodeFirst.sln` in Visual Studio.

3. **Configure the connection string:**
   Open `Web.config` and update the `connectionStrings` section to point to your SQL Server instance. A `Web.config.example` is included as a reference template.

4. **Restore NuGet packages:**
   Right-click the Solution in Solution Explorer → **"Restore NuGet Packages"**.

5. **Apply database migrations:**
   Open the Package Manager Console (`Tools > NuGet Package Manager > Package Manager Console`) and run:
   ```powershell
   Update-Database
   ```

6. **Run the application:**
   Press `F5` or click **Start** in Visual Studio. The app will open in your default browser.

7. **Register & log in:**
   Register a new account from the app's registration page, then log in to explore all features. To access admin features, assign the **Admin** role to your account via the Role Management screen.

---

## 📁 Project Structure

```
ClothShop/
├── Controllers/       # Backend logic — Products, Categories, Orders, Roles, Accounts
├── Models/            # EF Code First domain models and ViewModels
├── Views/             # Razor (.cshtml) views styled with Bootstrap 5
├── Scripts/           # Custom JavaScript for dynamic order processing
├── Images/            # Uploaded product images
├── App_Start/         # Route, filter, and Identity configuration
├── Migrations/        # Entity Framework migration history
├── Web.config         # App configuration (connection string, auth settings)
└── Web.config.example # Safe template — connection string with placeholder values
```

---

## 🔐 Security Notes

- **Never commit your real `Web.config`** if it contains production credentials. Use environment-specific transforms (`Web.Release.config`) or environment variables for deployment.
- The included `Web.config.example` shows the required structure with placeholder values safe for version control.

---

## 🤝 Contributing

Contributions are welcome. Feel free to open issues or submit pull requests for bug fixes, improvements, or new features.

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).

---

## 👤 Author

**Moin Uddin**

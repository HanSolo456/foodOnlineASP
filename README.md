# 🍕 FoodOnline — ASP.NET Core Food Ordering App

A full-featured food ordering web application built with **ASP.NET Core MVC**, **Entity Framework Core**, and **MySQL**. Customers can browse a menu, manage a shopping cart, check out with a delivery address, and view their order history.

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-10.0-512BD4?style=flat-square&logo=dotnet)
![MySQL](https://img.shields.io/badge/MySQL-8.0+-4479A1?style=flat-square&logo=mysql&logoColor=white)
![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square&logo=csharp)

---

## ✨ Features

- 🍽️ **Browse Menu** — filter by category and search by keyword
- 🛒 **Shopping Cart** — add, update, and remove items with live badge count in navbar
- 📦 **Checkout** — use a saved address or enter a new one
- 📋 **Order History** — view all past orders with full receipts
- 👤 **Account Dashboard** — manage saved delivery addresses
- 🔐 **Authentication** — register, login, logout via ASP.NET Core Identity
- 💅 **Premium UI** — glassmorphism navbar, animated hero section, responsive design

---

## 🖥️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 10 MVC |
| Language | C# 12 |
| Database | MySQL 8+ (via Pomelo EF Core driver) |
| ORM | Entity Framework Core 9 |
| Auth | ASP.NET Core Identity |
| Frontend | Bootstrap 5, Vanilla CSS |
| Session | ASP.NET Core Session (cart storage) |

---

## 🚀 Getting Started (Windows Setup)

Follow these steps exactly to get the project running on a fresh Windows machine.

### Step 1 — Install the .NET 10 SDK

1. Go to **https://dotnet.microsoft.com/download/dotnet/10.0**
2. Under **.NET 10.0 SDK**, click **Windows → x64 → Installer**
3. Run the downloaded `.exe` and follow the installer
4. Open **Command Prompt** and verify:
   ```cmd
   dotnet --version
   ```
   You should see `10.x.x`

---

### Step 2 — Install MySQL Server

1. Go to **https://dev.mysql.com/downloads/installer/**
2. Download **"MySQL Installer for Windows"** (the larger ~450 MB version)
3. Run the installer → choose **"Developer Default"** or **"Server only"**
4. During configuration, set the **root password** — remember it, you'll need it next
5. Complete the install and start the MySQL service

> ✅ The default port is **3306** — leave it unchanged.

---

### Step 3 — Install an IDE

**Option A — Visual Studio 2022** *(recommended for beginners)*
1. Download from **https://visualstudio.microsoft.com/vs/community/** (free)
2. Run installer → check the workload **"ASP.NET and web development"**
3. Click Install

**Option B — VS Code** *(lightweight)*
1. Download from **https://code.visualstudio.com/**
2. Install the **C# Dev Kit** extension from the Extensions panel

---

### Step 4 — Get the Code

**Option A — Clone with Git:**
```cmd
git clone https://github.com/YOUR_USERNAME/foodOnline_aspnet.git
cd foodOnline_aspnet
```

**Option B — Download ZIP:**
1. Click the green **Code** button on GitHub → **Download ZIP**
2. Extract the ZIP to any folder (e.g. `C:\Projects\foodOnline_aspnet`)
3. Open Command Prompt → `cd C:\Projects\foodOnline_aspnet`

---

### Step 5 — Configure the Database Connection

1. Navigate into the project folder:
   ```cmd
   cd FoodOnline
   ```
2. Copy the example config file:
   ```cmd
   copy appsettings.example.json appsettings.json
   ```
3. Open `appsettings.json` in any text editor (Notepad, VS Code, etc.)
4. Replace `YOUR_MYSQL_PASSWORD` with the MySQL root password you set in Step 2:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=127.0.0.1;Port=3306;User=root;Password=YOUR_PASSWORD_HERE;Database=FoodOnlineDb;"
     }
   }
   ```
5. Save the file

> ⚠️ **Do not commit `appsettings.json` to git** — it's already in `.gitignore` to protect your password.

---

### Step 6 — Create the Database

Make sure MySQL is running, then from inside the `FoodOnline` folder run:

```cmd
dotnet ef database update
```

This command:
- Creates the `FoodOnlineDb` database automatically
- Runs all migrations to build the tables
- Seeds initial menu data (pizzas, burgers, bowls, drinks)

> If you see **"command not found"** for `dotnet ef`, install the tools first:
> ```cmd
> dotnet tool install --global dotnet-ef
> ```
> Then re-run `dotnet ef database update`

---

### Step 7 — Run the App

```cmd
dotnet run
```

You'll see output like:
```
Now listening on: https://localhost:5001
Now listening on: http://localhost:5000
```

Open your browser and go to **https://localhost:5001**

> 💡 If your browser shows a security warning about the certificate, click **"Advanced → Proceed anyway"** — this is normal for local development.

---

### Step 8 — Create Your Account

1. Click **Register** in the top-right corner
2. Enter any email and password (min 6 characters with a number/symbol)
3. You're in! Start browsing the menu and placing orders.

---

## 📁 Project Structure

```
foodOnline_aspnet/
├── FoodOnline/                  ← Main ASP.NET Core project
│   ├── Controllers/             ← MVC Controllers (Cart, Menu, Orders, Account)
│   ├── Data/                    ← DbContext + seed data
│   ├── Infrastructure/          ← Session helpers
│   ├── Migrations/              ← EF Core database migrations
│   ├── Models/                  ← Data models & ViewModels
│   ├── ViewComponents/          ← Cart icon navbar component
│   ├── Views/                   ← Razor views (.cshtml files)
│   │   ├── Home/
│   │   ├── Menu/
│   │   ├── Cart/
│   │   ├── Orders/
│   │   ├── Account/
│   │   └── Shared/              ← Layout, partials, components
│   ├── wwwroot/                 ← Static files (CSS, JS, images)
│   │   └── css/site.css         ← Main design system
│   ├── appsettings.example.json ← Safe template — copy to appsettings.json
│   └── FoodOnline.csproj
├── .gitignore
└── README.md
```

---

## ⚙️ Common Troubleshooting

### ❌ "Unable to connect to MySQL" error
- Make sure MySQL service is running: open **Windows Services** → find **MySQL80** → Start
- Double-check the password in `appsettings.json`

### ❌ "dotnet ef: command not found"
```cmd
dotnet tool install --global dotnet-ef
```

### ❌ "The target migration doesn't exist"
```cmd
dotnet ef database drop --force
dotnet ef database update
```

### ❌ Port already in use
Change the port in `Properties/launchSettings.json`, or stop the other process using the port.

### ❌ CSS not loading / old styles showing
Hard refresh the browser: **Ctrl + Shift + R**

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/my-feature`
3. Commit your changes: `git commit -m "Add my feature"`
4. Push to the branch: `git push origin feature/my-feature`
5. Open a Pull Request

---

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

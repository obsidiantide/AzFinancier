<div align="center">

<!-- Animated typing header -->
<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=700&size=40&duration=3000&pause=1000&color=00D9FF&center=true&vCenter=true&width=600&height=80&lines=AzFinancier+%F0%9F%92%B0;Personal+Finance+Tracker;AI-Powered+Advisor" alt="Typing SVG" />

<br/>

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=18&duration=2000&pause=500&color=8B5CF6&center=true&vCenter=true&width=550&lines=Track+money.+Set+limits.+Get+AI+advice.+Export+reports." alt="Tagline" />

<br/><br/>

<!-- Badges -->
[![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![Groq](https://img.shields.io/badge/Groq_AI-F55036?style=for-the-badge&logo=probot&logoColor=white)](https://groq.com/)
[![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)](LICENSE)

<br/>

<!-- Animated wave -->
<img src="https://raw.githubusercontent.com/mayhemantt/mayhemantt/Update/svg/Bottom.svg" alt="wave" width="100%"/>

</div>

---

## 🎯 About

**AzFinancier** is a feature-rich console application for personal finance management built with **C#** and **.NET 10**. Track income and expenses in multiple currencies (**AZN ₼**, **USD $**, **EUR €**), set budget limits, generate monthly reports, export data to CSV, and get personalized financial advice powered by **Groq AI** — all stored locally in an **SQLite** database.

> 💡 All data is stored locally in `azfinancier.db` — your finances stay private.

---

## ✨ Features

<table>
<tr>
<td width="50%">

### 💰 Core Finance
- ➕ Add **income** and **expense** transactions
- � Multi-currency support: **AZN ₼ / USD $ / EUR €**
- �📋 View all transactions in a colored table
- ✏️ **Edit** existing transactions
- 🗑️ Delete transactions
- � Check **balance** overview
- 🗄️ **SQLite** database storage

</td>
<td width="50%">

### 🤖 AI & Analytics
- 🧠 **AI Financial Advisor** (Groq API)
- 📊 **Category summaries** with bar charts
- 🔍 **Filter** by type, date range, or **search** by keyword
- � **Monthly reports** with top expenses
- 🎯 **Budget limits** with overspending warnings
- 📁 **Export to CSV** for Excel
- 💡 Budget plans, savings tips, spending analysis

</td>
</tr>
</table>

---

## 🖥️ Menu Preview

```
  ╔════════════════════════════════════════════╗
  ║           AzFinancier - Main Menu          ║
  ╠════════════════════════════════════════════╣
  ║                                            ║
  ║   1.  ➕  Add Income                       ║
  ║   2.  ➖  Add Expense                      ║
  ║   3.  📋  View Transactions                ║
  ║   4.  💰  View Balance                     ║
  ║   5.  📊  Summary by Category              ║
  ║   6.  ✏️   Edit Transaction                 ║
  ║   7.  🗑️   Delete Transaction               ║
  ║   8.  🔍  Filter & Search                  ║
  ║   9.  📅  Monthly Report                   ║
  ║  10.  🎯  Budget Limits                    ║
  ║  11.  📁  Export to CSV                    ║
  ║  12.  🤖  AI Financial Advisor             ║
  ║   0.  🚪  Exit                             ║
  ║                                            ║
  ╚════════════════════════════════════════════╝
```

---

## 🏷️ Categories

<table>
<tr>
<td>

### 💚 Income
| # | Category |
|---|----------|
| 1 | Salary |
| 2 | Freelance |
| 3 | Investment |
| 4 | Gift |
| 5 | Other Income |

</td>
<td>

### ❤️ Expenses
| # | Category |
|---|----------|
| 1 | Food |
| 2 | Transport |
| 3 | Housing |
| 4 | Utilities |
| 5 | Entertainment |
| 6 | Healthcare |
| 7 | Education |
| 8 | Shopping |
| 9 | Other Expense |

</td>
</tr>
</table>

---

## 🎯 Budget Limits

Set spending limits per category and get automatic warnings:

| Status | Meaning |
|--------|---------|
| ✅ **OK** | Under 80% of limit |
| ⚡ **Warning** | Between 80–100% of limit |
| ⚠️ **OVER!** | Limit exceeded |

Warnings appear both in the **Summary** view and immediately after adding an expense.

---

## 💱 Multi-Currency

Every transaction can be in one of three currencies:

| Code | Symbol | Name |
|------|--------|------|
| AZN | ₼ | Azerbaijani Manat (default) |
| USD | $ | US Dollar |
| EUR | € | Euro |

---

## 🤖 AI Advisor

The built-in AI advisor connects to **Groq API** using the `llama-3.1-8b-instant` model.

| Feature | Description |
|---------|-------------|
| 💬 **Ask a question** | Ask anything about your finances |
| 📋 **Budget plan** | AI generates a monthly budget based on your data |
| 💡 **Savings tips** | Personalized tips to reduce spending |
| 📈 **Spending analysis** | Detailed breakdown of your habits |

> 🔑 You need a free API key from [console.groq.com](https://console.groq.com/) to use AI features.

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Groq API Key](https://console.groq.com/) *(optional, for AI features)*

### Installation

```bash
# 1. Clone the repository
git clone https://github.com/Mister-Robot-Cat/AzFinancier.git

# 2. Navigate to the project
cd AzFinancier

# 3. Restore dependencies
dotnet restore

# 4. Run the application
dotnet run --project Azfinancer
```

### Setting up AI

1. Go to [console.groq.com](https://console.groq.com/) and create a free account
2. Generate an API key
3. In the app, go to **Menu → 12** and the app will prompt you for the key

---

## 📁 Project Structure

```
AzFinancier/
│
├── 📄 Azfinancer.sln                  # Solution file
│
└── 📂 Azfinancer/
    ├── 📄 Azfinancer.csproj           # Project config (.NET 10 + SQLite)
    ├── 📄 Program.cs                  # Entry point & console UI (12 features)
    │
    ├── 📂 Models/
    │   ├── 📄 Transaction.cs          # Transaction model + currency symbol
    │   ├── 📄 TransactionType.cs      # Enum: Income, Expense
    │   ├── 📄 Category.cs             # Enum: Salary, Food, Transport...
    │   ├── 📄 Currency.cs             # Enum: AZN, USD, EUR
    │   └── � BudgetLimit.cs          # Budget limit per category
    │
    └── �📂 Services/
        ├── 📄 TransactionService.cs   # SQLite CRUD, limits, CSV, reports
        └── 📄 AiAdvisorService.cs     # Groq API integration
```

---

## �️ Data Storage

Transactions and budget limits are stored in a local **SQLite** database (`azfinancier.db`):

```sql
-- Transactions table
CREATE TABLE Transactions (
    Id TEXT PRIMARY KEY,
    Type INTEGER NOT NULL,        -- 0=Income, 1=Expense
    Category INTEGER NOT NULL,
    Amount REAL NOT NULL,
    Currency INTEGER NOT NULL,    -- 0=AZN, 1=USD, 2=EUR
    Description TEXT NOT NULL,
    Date TEXT NOT NULL
);

-- Budget limits table
CREATE TABLE BudgetLimits (
    Category INTEGER PRIMARY KEY,
    LimitAmount REAL NOT NULL
);
```

- ✅ Database is created automatically on first launch
- ✅ Data persists between sessions
- ✅ No external database server needed
- ✅ Auto-migration for existing databases

---

## ⚙️ Tech Stack

<div align="center">

| Technology | Purpose |
|:---:|:---:|
| ![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=flat-square&logo=dotnet&logoColor=white) | Runtime platform |
| ![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white) | Programming language |
| ![SQLite](https://img.shields.io/badge/SQLite-003B57?style=flat-square&logo=sqlite&logoColor=white) | Database |
| ![Groq](https://img.shields.io/badge/Groq_API-F55036?style=flat-square&logo=probot&logoColor=white) | AI advisor |

</div>

---

## 🗺️ Roadmap

- [x] Income & expense tracking
- [x] SQLite database storage
- [x] Category summaries with bar charts
- [x] Date & type filtering
- [x] AI financial advisor
- [x] Multi-currency support (AZN ₼ / USD $ / EUR €)
- [x] Edit transactions
- [x] Search by description
- [x] Monthly reports
- [x] Budget limits per category
- [x] Export to CSV
- [x] Welcome screen with balance overview
- [ ] Recurring transactions
- [ ] Currency conversion rates
- [ ] Password protection

---

<div align="center">

### ⭐ Star this repo if you find it useful!

<br/>

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=14&duration=2000&pause=1000&color=00D9FF&center=true&vCenter=true&width=400&lines=Made+with+%E2%9D%A4%EF%B8%8F+in+Azerbaijan+%F0%9F%87%A6%F0%9F%87%BF" alt="Footer" />

</div>

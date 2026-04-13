<div align="center">

<!-- Animated typing header -->
<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=700&size=40&duration=3000&pause=1000&color=00D9FF&center=true&vCenter=true&width=600&height=80&lines=AzFinancier+%F0%9F%92%B0;Personal+Finance+Tracker;AI-Powered+Advisor" alt="Typing SVG" />

<br/>

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=18&duration=2000&pause=500&color=8B5CF6&center=true&vCenter=true&width=500&lines=Track+your+money.+Get+AI+advice.+Stay+smart." alt="Tagline" />

<br/><br/>

<!-- Badges -->
[![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Groq](https://img.shields.io/badge/Groq_AI-F55036?style=for-the-badge&logo=probot&logoColor=white)](https://groq.com/)
[![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)](LICENSE)

<br/>

<!-- Animated wave -->
<img src="https://raw.githubusercontent.com/mayhemantt/mayhemantt/Update/svg/Bottom.svg" alt="wave" width="100%"/>

</div>

---

## 🎯 About

**AzFinancier** is a console application for personal finance management built with **C#** and **.NET 10**. It helps you track income and expenses, analyze your budget with visual charts, and get personalized financial advice powered by **Groq AI**.

> 💡 All data is stored locally in `transactions.json` — your finances stay private.

---

## ✨ Features

<table>
<tr>
<td width="50%">

### 💰 Core Finance
- ➕ Add **income** and **expense** transactions
- 📋 View all transactions in a colored table
- 💵 Check **balance** (income vs expenses)
- 🗑️ Delete transactions
- 📁 Auto-save to JSON file

</td>
<td width="50%">

### 🤖 AI & Analytics
- 🧠 **AI Financial Advisor** (Groq API)
- 📊 **Category summaries** with bar charts
- 🔍 **Filter** by type or date range
- 💡 Get **budget plans** and **savings tips**
- 📈 **Spending analysis** with recommendations

</td>
</tr>
</table>

---

## 🖥️ Menu Preview

```
  ╔══════════════════════════════════════╗
  ║       AzFinancier - Main Menu        ║
  ╠══════════════════════════════════════╣
  ║  1. Add Income                       ║
  ║  2. Add Expense                      ║
  ║  3. View Transactions                ║
  ║  4. View Balance                     ║
  ║  5. View Summary by Category         ║
  ║  6. Delete Transaction               ║
  ║  7. Filter Transactions              ║
  ║  8. AI Financial Advisor             ║
  ║  0. Exit                             ║
  ╚══════════════════════════════════════╝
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

# 3. Run the application
dotnet run --project Azfinancer
```

### Setting up AI

1. Go to [console.groq.com](https://console.groq.com/) and create a free account
2. Generate an API key
3. In the app, go to **Menu → 8 → 5** and paste your key

---

## 📁 Project Structure

```
AzFinancier/
│
├── 📄 Azfinancer.sln                  # Solution file
│
└── 📂 Azfinancer/
    ├── 📄 Azfinancer.csproj           # Project configuration (.NET 10)
    ├── 📄 Program.cs                  # Entry point & console UI
    │
    ├── 📂 Models/
    │   ├── 📄 Transaction.cs          # Transaction model (Id, Amount, Date...)
    │   ├── 📄 TransactionType.cs      # Enum: Income, Expense
    │   └── 📄 Category.cs             # Enum: Salary, Food, Transport...
    │
    └── 📂 Services/
        ├── 📄 TransactionService.cs   # CRUD operations, filtering, statistics
        └── 📄 AiAdvisorService.cs     # Groq API integration
```

---

## 💾 Data Storage

Transactions are saved locally in `transactions.json`:

```json
[
  {
    "Id": "a1b2c3d4-...",
    "Type": 1,
    "Category": 5,
    "Amount": 42.50,
    "Description": "Groceries",
    "Date": "2026-04-13T10:30:00"
  }
]
```

- ✅ File is created automatically on first transaction
- ✅ Data persists between sessions
- ✅ No database required

---

## ⚙️ Tech Stack

<div align="center">

| Technology | Purpose |
|:---:|:---:|
| ![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=flat-square&logo=dotnet&logoColor=white) | Runtime platform |
| ![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white) | Programming language |
| ![JSON](https://img.shields.io/badge/JSON-000000?style=flat-square&logo=json&logoColor=white) | Data storage |
| ![Groq](https://img.shields.io/badge/Groq_API-F55036?style=flat-square&logo=probot&logoColor=white) | AI advisor |

</div>

---

## 🗺️ Roadmap

- [x] Income & expense tracking
- [x] JSON file storage
- [x] Category summaries with charts
- [x] Date & type filtering
- [x] AI financial advisor
- [ ] Export to CSV
- [ ] Monthly reports
- [ ] Budget limits per category
- [ ] Multi-currency support (AZN)
- [ ] Recurring transactions

---

<div align="center">

### ⭐ Star this repo if you find it useful!

<br/>

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=14&duration=2000&pause=1000&color=00D9FF&center=true&vCenter=true&width=400&lines=Made+with+%E2%9D%A4%EF%B8%8F+in+Azerbaijan+%F0%9F%87%A6%F0%9F%87%BF" alt="Footer" />

</div>

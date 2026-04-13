<div align="center">

<!-- Animated gradient line -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:00D9FF,50:8B5CF6,100:F55036&height=200&section=header&text=AzFinancier%20%F0%9F%92%B0&fontSize=50&fontColor=ffffff&animation=fadeIn&fontAlignY=35&desc=Personal%20Finance%20Tracker%20%7C%20AI-Powered&descSize=18&descAlignY=55&descColor=ffffff" width="100%" />

<!-- Animated typing -->
<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=22&duration=2500&pause=800&color=00D9FF&center=true&vCenter=true&multiline=true&repeat=true&width=650&height=80&lines=%F0%9F%92%B1+Track+money+in+AZN+%E2%82%BC+%7C+USD+%24+%7C+EUR+%E2%82%AC;%F0%9F%8E%AF+Set+budget+limits+%26+get+warnings;%F0%9F%A4%96+Get+AI+financial+advice+from+Groq;%F0%9F%93%81+Export+reports+to+CSV" alt="Typing SVG" />

<br/>

<!-- Badges row 1 -->
[![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![Groq](https://img.shields.io/badge/Groq_AI-F55036?style=for-the-badge&logo=probot&logoColor=white)](https://groq.com/)
[![License](https://img.shields.io/badge/License-MIT-yellow?style=for-the-badge)](LICENSE)

<br/>

<!-- Stats counters -->
<img src="https://img.shields.io/badge/Features-12-00D9FF?style=flat-square&labelColor=1a1a2e" />
<img src="https://img.shields.io/badge/Currencies-3-8B5CF6?style=flat-square&labelColor=1a1a2e" />
<img src="https://img.shields.io/badge/Categories-14-F55036?style=flat-square&labelColor=1a1a2e" />
<img src="https://img.shields.io/badge/AI_Model-LLaMA_3.1-10B981?style=flat-square&labelColor=1a1a2e" />
<img src="https://img.shields.io/badge/Storage-SQLite-003B57?style=flat-square&labelColor=1a1a2e" />

</div>

<!-- Animated wave separator -->
<img src="https://raw.githubusercontent.com/mayhemantt/mayhemantt/Update/svg/Bottom.svg" alt="wave" width="100%"/>

<br/>

## <img src="https://media.giphy.com/media/iY8CRBdQXODJSCERIr/giphy.gif" width="30"> About

**AzFinancier** is a feature-rich console application for personal finance management built with **C#** and **.NET 10**. Track income and expenses in multiple currencies, set budget limits, generate monthly reports, export data to CSV, and get personalized financial advice powered by **Groq AI**.

<div align="center">

```
  ₼  A z F i n a n c i e r  ₼
  ───────────────────────────
  💵 Track   📊 Analyze   🤖 Advise   📁 Export
```

</div>

> 💡 All data is stored locally in `azfinancier.db` — your finances stay **100% private**.

---

## <img src="https://media.giphy.com/media/WUlplcMpOCEmTGBtBW/giphy.gif" width="30"> Features

<div align="center">

<table>
<tr>
<td width="50%" valign="top">

### <img src="https://media.giphy.com/media/LMt9638dO8dftAjtco/giphy.gif" width="20"> Core Finance

| | Feature |
|---|---------|
| ➕ | Add **income** transactions |
| ➖ | Add **expense** transactions |
| 💱 | **3 currencies**: AZN ₼ / USD $ / EUR € |
| 📋 | View colored transaction table |
| ✏️ | **Edit** existing transactions |
| 🗑️ | Delete transactions |
| 💰 | Balance overview |
| 🗄️ | **SQLite** database |

</td>
<td width="50%" valign="top">

### <img src="https://media.giphy.com/media/SvFocn0wNMx0iv2rYz/giphy.gif" width="20"> AI & Analytics

| | Feature |
|---|---------|
| � | **AI Financial Advisor** (Groq) |
| 📊 | Category summaries + bar charts |
| 🔍 | Filter by type / date / keyword |
| 📅 | **Monthly reports** + top expenses |
| 🎯 | **Budget limits** + warnings |
| 📁 | **Export to CSV** |
| 💡 | Budget plans & savings tips |
| 📈 | Spending analysis |

</td>
</tr>
</table>

</div>

---

## <img src="https://media.giphy.com/media/LnQjpWaON8nhr21vNW/giphy.gif" width="30"> Menu Preview

<div align="center">

```
  === AzFinancier - Menu ===
   1. Add Income           7. Delete Transaction
   2. Add Expense          8. Filter & Search
   3. View Transactions    9. Monthly Report
   4. View Balance        10. Budget Limits
   5. Summary             11. Export to CSV
   6. Edit Transaction    12. AI Advisor
   0. Exit
```

</div>

---

## <img src="https://media.giphy.com/media/jSKBmKkvo2dPQQtsR1/giphy.gif" width="30"> Categories

<div align="center">

<table>
<tr>
<td align="center">

### 💚 Income

```
┌────┬──────────────┐
│  1 │ Salary       │
│  2 │ Freelance    │
│  3 │ Investment   │
│  4 │ Gift         │
│  5 │ Other Income │
└────┴──────────────┘
```

</td>
<td align="center">

### ❤️ Expenses

```
┌────┬───────────────┐
│  1 │ Food          │
│  2 │ Transport     │
│  3 │ Housing       │
│  4 │ Utilities     │
│  5 │ Entertainment │
│  6 │ Healthcare    │
│  7 │ Education     │
│  8 │ Shopping      │
│  9 │ Other Expense │
└────┴───────────────┘
```

</td>
</tr>
</table>

</div>

---

## 🎯 Budget Limits

<div align="center">

Set spending limits per category and get **automatic warnings**:

```
  Food            Limit: 200.00₼  Spent: 150.00₼  (75%) ✅ OK
  Transport       Limit: 100.00₼  Spent:  85.00₼  (85%) ⚡ Warning
  Entertainment   Limit:  50.00₼  Spent:  62.00₼ (124%) ⚠️ OVER!
```

| Status | Condition | Color |
|:---:|:---:|:---:|
| ✅ **OK** | Under 80% | 🟢 Green |
| ⚡ **Warning** | 80–100% | 🟡 Yellow |
| ⚠️ **OVER!** | Over 100% | 🔴 Red |

</div>

> Warnings appear in **Summary** and immediately after adding an expense.

---

## 💱 Multi-Currency

<div align="center">

| | Code | Symbol | Name |
|:---:|:---:|:---:|:---:|
| 🇦🇿 | **AZN** | ₼ | Azerbaijani Manat *(default)* |
| 🇺🇸 | **USD** | $ | US Dollar |
| 🇪🇺 | **EUR** | € | Euro |

</div>

---

## <img src="https://media.giphy.com/media/VgCDAzcKvsR6OM0uWg/giphy.gif" width="30"> AI Advisor

<div align="center">

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=16&duration=2000&pause=500&color=F55036&center=true&vCenter=true&width=500&lines=Powered+by+Groq+%7C+LLaMA+3.1+8B+Instant" alt="AI Model" />

</div>

| | Feature | What it does |
|:---:|---------|-------------|
| 💬 | **Ask a question** | Ask anything about your finances |
| 📋 | **Budget plan** | AI creates a monthly budget from your data |
| 💡 | **Savings tips** | 3 personalized tips to save money |
| 📈 | **Analysis** | Spending breakdown + recommendations |

<div align="center">

```
  --- AI Advisor ---
  1. Ask question  2. Budget plan  3. Savings tips  4. Analysis  5. Reset key  0. Back
  Select: 1
  Question: How can I reduce my food expenses?
  Thinking...
  Based on your data, you spend 35% on food. Here are tips:
  1. Cook at home more often...
```

</div>

> 🔑 Get a **free** API key from [console.groq.com](https://console.groq.com/)

---

## <img src="https://media.giphy.com/media/QssGEmpkyEOhBCb7e1/giphy.gif" width="30"> Getting Started

### Prerequisites

<div align="center">

| Requirement | Link |
|:---:|:---:|
| ![.NET](https://img.shields.io/badge/.NET_10_SDK-512BD4?style=flat-square&logo=dotnet&logoColor=white) | [Download](https://dotnet.microsoft.com/download) |
| ![Groq](https://img.shields.io/badge/Groq_API_Key-F55036?style=flat-square&logo=probot&logoColor=white) | [Get free key](https://console.groq.com/) *(optional)* |

</div>

### Installation

```bash
# Clone
git clone https://github.com/Mister-Robot-Cat/AzFinancier.git

# Go to project
cd AzFinancier

# Restore packages
dotnet restore

# Run
dotnet run --project Azfinancer
```

### Setting up AI

```
Step 1:  Go to console.groq.com → Create account
Step 2:  Generate an API key
Step 3:  Run app → Menu 12 → Enter key when prompted
```

---

## 📁 Project Structure

```
AzFinancier/
│
├── 📄 Azfinancer.sln              # Solution file
│
└── 📂 Azfinancer/
    ├── 📄 Azfinancer.csproj       # .NET 10 + SQLite
    ├── 📄 Program.cs              # Console UI (12 features)
    │
    ├── 📂 Models/
    │   ├── 📄 Transaction.cs      # Transaction + CurrencySymbol
    │   ├── 📄 TransactionType.cs  # Income / Expense
    │   ├── 📄 Category.cs         # 14 categories
    │   └── 📄 Currency.cs         # AZN / USD / EUR
    │
    └── 📂 Services/
        ├── 📄 TransactionService.cs  # SQLite CRUD + limits + CSV
        └── 📄 AiAdvisorService.cs    # Groq API integration
```

---

## 🗄️ Data Storage

<div align="center">

<img src="https://img.shields.io/badge/Database-SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white" />

</div>

```sql
CREATE TABLE Transactions (
    Id TEXT PRIMARY KEY,
    Type INTEGER NOT NULL,      -- 0 = Income, 1 = Expense
    Category INTEGER NOT NULL,
    Amount REAL NOT NULL,
    Currency INTEGER NOT NULL,  -- 0 = AZN, 1 = USD, 2 = EUR
    Description TEXT NOT NULL,
    Date TEXT NOT NULL
);

CREATE TABLE BudgetLimits (
    Category INTEGER PRIMARY KEY,
    LimitAmount REAL NOT NULL
);
```

<div align="center">

| | Feature |
|:---:|:---:|
| ✅ | Auto-creates on first launch |
| ✅ | Persists between sessions |
| ✅ | No server needed |
| ✅ | Auto-migration for old DBs |

</div>

---

## ⚙️ Tech Stack

<div align="center">

<img src="https://skillicons.dev/icons?i=dotnet,cs,sqlite" alt="Tech Icons" />

<br/><br/>

| Technology | Version | Purpose |
|:---:|:---:|:---:|
| ![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white) | 10 | Runtime |
| ![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white) | 13 | Language |
| ![SQLite](https://img.shields.io/badge/SQLite-003B57?style=flat-square&logo=sqlite&logoColor=white) | 3 | Database |
| ![Groq](https://img.shields.io/badge/Groq-F55036?style=flat-square&logo=probot&logoColor=white) | v1 | AI API |
| ![LLaMA](https://img.shields.io/badge/LLaMA_3.1-8B-10B981?style=flat-square) | 8B | AI Model |

</div>

---

## 🗺️ Roadmap

<div align="center">

| Status | Feature |
|:---:|:---|
| ✅ | Income & expense tracking |
| ✅ | SQLite database storage |
| ✅ | Category summaries with bar charts |
| ✅ | Date & type filtering |
| ✅ | AI financial advisor (Groq) |
| ✅ | Multi-currency (AZN ₼ / USD $ / EUR €) |
| ✅ | Edit transactions |
| ✅ | Search by description |
| ✅ | Monthly reports |
| ✅ | Budget limits per category |
| ✅ | Export to CSV |
| ⬜ | Recurring transactions |
| ⬜ | Currency conversion rates |
| ⬜ | Password protection |

</div>

---

## 📊 How It Works

<div align="center">

```mermaid
flowchart LR
    A[👤 User] --> B[📱 Console App]
    B --> C[🗄️ SQLite DB]
    B --> D[🤖 Groq AI]
    B --> E[📁 CSV Export]
    C --> B
    D --> B
    style A fill:#00D9FF,color:#000
    style B fill:#8B5CF6,color:#fff
    style C fill:#003B57,color:#fff
    style D fill:#F55036,color:#fff
    style E fill:#10B981,color:#fff
```

</div>

---

<div align="center">

<!-- Snake animation -->
<picture>
  <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/platane/snk/output/github-contribution-grid-snake-dark.svg" />
  <source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/platane/snk/output/github-contribution-grid-snake.svg" />
  <img alt="github contribution grid snake animation" src="https://raw.githubusercontent.com/platane/snk/output/github-contribution-grid-snake.svg" width="100%" />
</picture>

<br/><br/>

<!-- Animated star request -->
<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=24&duration=3000&pause=1000&color=FFD700&center=true&vCenter=true&width=500&lines=%E2%AD%90+Star+this+repo+if+you+like+it!;%F0%9F%99%8F+Thanks+for+visiting!" alt="Star" />

<br/><br/>

<!-- Footer wave -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:00D9FF,50:8B5CF6,100:F55036&height=120&section=footer&animation=twinkling" width="100%" />

<br/>

<img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=14&duration=2000&pause=1000&color=00D9FF&center=true&vCenter=true&width=500&lines=Made+with+%E2%9D%A4%EF%B8%8F+in+Azerbaijan+%F0%9F%87%A6%F0%9F%87%BF+%7C+Powered+by+.NET+10+%26+Groq+AI" alt="Footer" />

</div>

# AzFinancier

A console application for personal finance tracking with an AI advisor.

## Features

- **Income & Expense Tracking** — add transactions with categories
- **Budget Analysis** — view balance and category summaries
- **Filtering** — by transaction type and date range
- **AI Advisor** — financial advice, budget plans, savings tips (Groq API)

## Categories

**Income:** Salary, Freelance, Investment, Gift, OtherIncome  
**Expenses:** Food, Transport, Housing, Utilities, Entertainment, Healthcare, Education, Shopping, OtherExpense

## Installation

```bash
git clone <repo-url>
cd AzFinancier
dotnet run --project Azfinancer
```

## Requirements

- .NET 10
- Groq API key (for AI features)

## Structure

```
Azfinancer/
├── Models/          # Transaction, Category, TransactionType
├── Services/        # TransactionService, AiAdvisorService
└── Program.cs       # Console interface
```

Data is stored in `transactions.json`.

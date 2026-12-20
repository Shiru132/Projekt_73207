# Schemat bazy danych

## Categories

| Kolumna | Typ SQLite | Znaczenie |
|---|---|---|
| Id | INTEGER PRIMARY KEY | Identyfikator kategorii |
| Name | TEXT NOT NULL | Nazwa kategorii |
| Kind | INTEGER NOT NULL | 0 - przychód, 1 - wydatek |

Ograniczenie `UNIQUE(Name, Kind)` blokuje powtórzenie nazwy w obrębie tego samego rodzaju kategorii.

## Transactions

| Kolumna | Typ SQLite | Znaczenie |
|---|---|---|
| Id | INTEGER PRIMARY KEY | Identyfikator transakcji |
| AmountCents | INTEGER NOT NULL | Kwota w groszach |
| TransactionDate | TEXT NOT NULL | Data `yyyy-MM-dd` |
| Description | TEXT NOT NULL | Opis |
| Kind | INTEGER NOT NULL | 0 - przychód, 1 - wydatek |
| CategoryId | INTEGER NOT NULL | Klucz obcy do `Categories.Id` |

## MonthlyBudgets

Tabela przechowuje identyfikator kategorii, rok, miesiąc i limit w groszach. Ograniczenie `UNIQUE(CategoryId, BudgetYear, BudgetMonth)` zapewnia jeden limit dla kategorii w danym miesiącu.

## SavingsGoals

Tabela przechowuje nazwę celu, kwotę docelową w groszach, aktualnie zebraną kwotę w groszach i opcjonalną datę docelową.

## Relacje

`Categories` 1:N `Transactions` oraz `Categories` 1:N `MonthlyBudgets`. Usunięcie kategorii używanej przez transakcję lub budżet jest blokowane przez `ON DELETE RESTRICT`.

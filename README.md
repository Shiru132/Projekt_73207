# Menedżer budżetu domowego i oszczędności

Aplikacja desktopowa w C# z interfejsem Windows Forms i bazą SQLite. Projekt przygotowany jako indywidualny projekt z programowania obiektowego.

## Funkcje

- Rejestrowanie przychodów i wydatków.
- Dodawanie, zmiana nazwy i usuwanie kategorii.
- Ustalanie miesięcznych limitów wydatków z automatycznym wyliczaniem wykorzystania limitu.
- Tworzenie celów oszczędnościowych, edycja, usuwanie i dopisywanie wpłat.
- Podsumowanie bieżącego miesiąca: przychody, wydatki, bilans i zgromadzone oszczędności.
- Trwały zapis danych w lokalnej bazie SQLite.

## Technologie

- C# 14 / .NET 10 LTS
- Windows Forms
- Microsoft.Data.Sqlite 10.0.16
- SQLite

Aplikacja wymaga systemu Windows i .NET 10 SDK. .NET 10 jest linią LTS; informacje o cyklu wsparcia znajdują się w [polityce wsparcia .NET](https://dotnet.microsoft.com/platform/support/policy).

## Uruchomienie w Visual Studio

1. Zainstaluj Visual Studio 2026 z komponentem **.NET desktop development** albo .NET 10 SDK.
2. Otwórz `HouseholdBudgetManager.csproj`.
3. Przywróć pakiety NuGet (Visual Studio zrobi to automatycznie; w terminalu można użyć `dotnet restore`).
4. Uruchom projekt klawiszem F5 lub poleceniem `dotnet run`.

## Uruchomienie z terminala

W katalogu zawierającym plik `HouseholdBudgetManager.csproj`:

```powershell
dotnet restore
dotnet build
dotnet run
```

## Baza danych

Przy pierwszym uruchomieniu aplikacja tworzy bazę `household-budget.db` w katalogu:

`%LOCALAPPDATA%\HouseholdBudgetManager\`

Schemat jest inicjalizowany automatycznie. Przy pierwszym uruchomieniu dodawane są przykładowe kategorie. Baza nie jest umieszczana w repozytorium i nie jest częścią archiwum źródłowego.

Kwoty są przechowywane jako całkowita liczba groszy (`INTEGER`), a daty w formacie `yyyy-MM-dd`. Zapobiega to zapisywaniu kwot pieniężnych jako przybliżonych liczb zmiennoprzecinkowych.

## Architektura

- `Models/` - encje domenowe i typ transakcji.
- `Data/` - konfiguracja SQLite, inicjalizacja schematu oraz konwersja kwot.
- `Data/Repositories/` - operacje CRUD wykonywane na tabelach.
- `Services/` - walidacja i logika operacji biznesowych.
- `UI/` - formularz główny i formularze dialogowe.

Warstwa interfejsu nie wykonuje bezpośrednio zapytań SQL. Wywołuje serwisy, które korzystają z repozytoriów.

## Zastosowanie OOP

- **Abstrakcja:** `FinancialTransaction` jest abstrakcyjną klasą opisującą wspólne cechy transakcji.
- **Dziedziczenie:** `Income` i `Expense` dziedziczą po `FinancialTransaction`.
- **Polimorfizm:** repozytorium zwraca kolekcję `FinancialTransaction`; właściwość `DisplayType` zwraca opis zależny od rzeczywistego typu obiektu.
- **Enkapsulacja:** modele kontrolują tworzenie danych przez konstruktory, prywatne settery i walidację, a SQL znajduje się w klasach repozytoriów.

## Klasy

Projekt zawiera więcej niż 10 klas, m.in. `Category`, `FinancialTransaction`, `Income`, `Expense`, `MonthlyBudget`, `SavingsGoal`, `FinancialSummary`, `DatabaseContext`, `CategoryRepository`, `TransactionRepository`, `BudgetRepository`, `SavingsGoalRepository`, `CategoryService`, `TransactionService`, `BudgetService`, `SavingsGoalService`, `FinanceReportService`, `MainForm` oraz formularze dialogowe.

## Git

Po utworzeniu własnego repozytorium GitHub:

```bash
git init
git add .
git commit -m "Initial household budget manager"
git branch -M main
git remote add origin https://github.com/Shiru132/HouseholdBudgetManager.git
git push -u origin main
```

Proponowany adres repozytorium dla konta `Shiru132` to `https://github.com/Shiru132/HouseholdBudgetManager`. Repozytorium nie zostało utworzone przez ten proces. Najpierw utwórz na GitHubie puste repozytorium o nazwie `HouseholdBudgetManager`, a następnie wykonaj powyższe polecenia. Dopiero po wypchnięciu kodu adres będzie prowadził do rzeczywistego repozytorium.

## Uwaga dotycząca weryfikacji i użycia narzędzi wspomagających

Kod i dokumentacja zostały przygotowane z pomocą narzędzia ChatGPT. Autor powinien samodzielnie przeczytać, zrozumieć, zweryfikować i dostosować rozwiązanie oraz uzgodnić dopuszczalny zakres użycia narzędzi SI z prowadzącym. Kod nie został skompilowany ani uruchomiony w środowisku przygotowania archiwum, ponieważ nie było dostępne .NET SDK.

## Ograniczenia aktualnej wersji

- Aplikacja jest przeznaczona dla Windows (WinForms).
- Obsługiwana jest jedna lokalna baza danych i jeden profil użytkownika na komputerze; nie ma logowania ani synchronizacji sieciowej.
- Kwoty są wyświetlane w PLN.
- Nie ma importu wyciągów bankowych ani integracji z bankowością.
- W tej sesji nie było dostępnego .NET SDK, dlatego nie wykonano kompilacji ani uruchomienia GUI. Przed oddaniem należy uruchomić `dotnet restore`, `dotnet build` i sprawdzić scenariusze z `docs/Manual_Test_Plan.md` na komputerze z Windows i .NET 10 SDK.

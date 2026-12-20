# Scenariusze testów manualnych

Testy należy wykonać w Windows z zainstalowanym .NET 10 SDK. Przed testami zamknij aplikację i (opcjonalnie) usuń testową bazę z `%LOCALAPPDATA%\HouseholdBudgetManager\household-budget.db`, aby sprawdzić inicjalizację.

| ID | Obszar | Czynność | Oczekiwany rezultat |
|---|---|---|---|
| T01 | Start | Uruchom program przy braku bazy | Baza zostaje utworzona, pojawiają się przykładowe kategorie |
| T02 | Kategorie | Dodaj kategorię wydatku „Podróże” | Kategoria pojawia się na liście |
| T03 | Kategorie | Dodaj ponownie kategorię o tej samej nazwie i typie | Program odmawia zapisu i pokazuje komunikat |
| T04 | Transakcje | Dodaj przychód z kategorią przychodową | Transakcja jest widoczna na liście |
| T05 | Transakcje | Dodaj wydatek z kategorią wydatkową | Wydatek jest widoczny na liście |
| T06 | Walidacja | Spróbuj zapisać opis pusty lub bez kategorii | Zapis zostaje zablokowany |
| T07 | Transakcje | Edytuj istniejącą transakcję | Zmiany są widoczne na liście i w podsumowaniu |
| T08 | Transakcje | Usuń istniejącą transakcję | Rekord znika, a podsumowanie jest przeliczone |
| T09 | Budżety | Dodaj limit dla kategorii wydatkowej i miesiąca | Budżet pojawia się na liście |
| T10 | Budżety | Dodaj drugi budżet dla tej samej kategorii i miesiąca | SQLite odrzuca duplikat; użytkownik dostaje komunikat |
| T11 | Budżety | Dodaj wydatek w kategorii i miesiącu z budżetem | Wartość „Wydano” i „Pozostało” aktualizuje się |
| T12 | Cele | Dodaj cel oszczędnościowy | Cel pojawia się na liście z postępem 0% |
| T13 | Cele | Dopisz wpłatę do celu | Kwota zebrana i procent postępu zwiększają się |
| T14 | Cele | Zmień cel lub usuń go | Lista pokazuje aktualny stan lub usuwa rekord |
| T15 | Trwałość | Zamknij i ponownie uruchom program | Wcześniej zapisane dane pozostają w bazie |
| T16 | Kategorie | Spróbuj usunąć kategorię używaną przez rekord | Baza chroni powiązane dane, a program pokazuje komunikat |

## Uwaga

To są scenariusze do wykonania, a nie potwierdzenie, że testy już przeszły. Po uruchomieniu należy zapisać faktyczny wynik i ewentualne błędy.

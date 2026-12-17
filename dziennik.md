## 2026-12-10 — wpis wsteczny: budowa 2
- Przyjęte bez sprawdzenia: to, że zapis i wybór notatki z listy działają poprawnie. W rundy/runda-2.md ta sama notatka "Zakupy" występuje dwa razy z tą samą godziną, a w kodzie wybranie notatki z listy i kliknięcie "Zapisz notatkę" zawsze tworzy nową notatkę zamiast aktualizować starą.
- Wynik: zachowanie wyszło dopiero przy czytaniu plików z rund. Wtedy nie sprawdzałem, ile wpisów jest w pliku po zapisie.
- Nie wiadomo: czy opis notatnika z budowy 2 obiecuje edycję istniejących notatek. Jeśli tak, to duplikaty są błędem.

## 2026-12-17 — notatnik, sprawdzenie dzisiejsze
- Sprawdzone: dotnet build → najpierw 8 błędów CS0579 (zduplikowane atrybuty). Przyczyna: w folderze projektu leżał folder tests z resztkami builda starego projektu notatnik.Tests, które build kompilował drugi raz. Ustaliłem to, budując świeży klon z GitHuba (bez błędów) i porównując zawartość folderów. Po usunięciu folderu tests → powodzenie.
- Sprawdzone: zapis notatek w aplikacji uruchomionej ze świeżego klonu: zapisałem 3 notatki, w pliku było 6 wpisów (3 stare zachowane, 3 nowe), najnowsze na górze. Plik notatki.md skopiowałem do głównego folderu.
- Nie wiadomo: zapisu w głównym folderze nie sprawdzałem osobno po naprawie builda. Nie wiem też, co się stanie, gdy plik notatki.md jest otwarty w innym programie.

## Nazwa, której nie umiałem wytłumaczyć
- Nazwa: RegexOptions.Compiled (z MainWindow.axaml.cs, wyrażenie regularne do nagłówków wpisów)
- Dokumentacja: https://learn.microsoft.com/en-us/dotnet/standard/base-types/regular-expression-options
- Odczytano: 2026-12-17
- Co robi: zamienia wyrażenie regularne na kod CIL zamiast je interpretować, więc dopasowania są szybsze, ale pierwsze utworzenie obiektu trwa dłużej. Dokumentacja zaleca, gdzie się da, używać wyrażeń generowanych w czasie kompilacji (source generators).
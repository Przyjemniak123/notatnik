# Rozbierz to

Fragment z lekcji 3d miał cztery błędy. Pierwszy (SaveFileDialog) był rozebrany w lekcji, poniżej trzy pozostałe.

## Błąd 2: Timer poza wątkiem interfejsu
- Na czym polega: System.Timers.Timer woła Elapsed na wątku w tle, a kod zmienia StatusText.Text, czyli element interfejsu. Avalonia pozwala to robić tylko na wątku interfejsu, więc rzuca wyjątek "Call from invalid thread". Dodatkowo timer tylko wypisuje "Zapisano" i niczego nie zapisuje.
- Kształt halucynacji: coś, co istnieje, użyte źle.
- Kiedy się ujawni: przy uruchomieniu, po pierwszym tyknięciu (po ok. 60 sekundach), nie przy budowaniu.
- Czym sprawdzić: uruchomić aplikację i poczekać na tyknięcie (można skrócić interwał do 2 s). Poprawka: DispatcherTimer, który woła funkcję na wątku interfejsu.
- Mój notatnik: nie ma tego błędu. Wyszukałem "Timer" w całym projekcie i nie ma żadnego timera ani autozapisu. StatusText zmieniam tylko w obsłudze kliknięcia i przy starcie, czyli na wątku interfejsu.

## Błąd 3: Nadpisanie całego pliku
- Na czym polega: File.WriteAllText zastępuje całą zawartość pliku, więc zapis jednej notatki kasuje pozostałe. Dodatkowo path może być null, gdy użytkownik anuluje okno wyboru pliku.
- Kształt halucynacji: coś, co istnieje, użyte źle (kod działa i nie zgłasza błędu, a po cichu niszczy dane).
- Kiedy się ujawni: dopiero po kilku zapisach, gdy w pliku jest już więcej niż jedna notatka.
- Czym sprawdzić: zapisać 3 notatki i policzyć wpisy w pliku.
- Mój notatnik: nie ma tego błędu. SaveButton_Click najpierw czyta istniejący plik, dokleja nową notatkę na początku i dopiero zapisuje całość. Sprawdziłem w działaniu: po zapisie 3 nowych notatek w pliku było 6 wpisów (3 stare zachowane i 3 nowe). Okno wyboru pliku nie występuje, więc path nie może być null.

## Błąd 4: Nieprawdziwy komentarz o obsłudze błędów
- Na czym polega: komentarz twierdzi, że obsługa błędów zapisu jest w środku, a w kodzie nie ma try/catch. Zapis może wyrzucić wyjątek (zajęty plik, brak uprawnień) i zamknąć aplikację.
- Kształt halucynacji: zdanie o kodzie, które nie jest prawdą.
- Kiedy się ujawni: nie ujawni się samo. Kompilator nie sprawdza komentarzy, a błąd zobaczy się dopiero przy awarii zapisu.
- Czym sprawdzić: tylko przez przeczytanie kodu metody i poszukanie try/catch.
- Mój notatnik: tu jest prawda. Zapis w SaveButton_Click jest w try/catch, przy błędzie notatka jest usuwana z listy i pokazuje się komunikat. Sprawdziłem to, czytając metodę. W kodzie nie ma komentarzy obiecujących coś, czego nie ma.
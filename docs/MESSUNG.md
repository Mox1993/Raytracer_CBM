# Messreihe: Renderzeiten mit 1 Thread und allen Kernen

Gemessen an Tag 8, nachdem `Parallel.For` über die Bildzeilen eingebaut war. Die Tabelle stammt unverändert aus dem ursprünglichen Projektplan.

| Auflösung | Samples | Tiefe | 1 Thread | Alle Kerne | Faktor |
| --- | --- | --- | --- | --- | --- |
| 400 × 225 | 10 | 10 | 0,22 s | 0,08 s | 2,8 |
| 400 × 225 | 50 | 10 | 1,02 s | 0,14 s | 7,3 |
| 400 × 225 | 100 | 10 | 2,02 s | 0,26 s | 7,8 |
| 400 × 225 | 200 | 10 | 4,00 s | 0,51 s | 7,8 |
| 400 × 225 | 10 | 50 | 0,22 s | 0,04 s | 5,5 |
| 400 × 225 | 50 | 50 | 1,04 s | 0,15 s | 6,9 |
| 400 × 225 | 100 | 50 | 2,07 s | 0,29 s | 7,1 |
| 400 × 225 | 200 | 50 | 4,15 s | 0,67 s | 6,2 |
| 854 × 480 | 10 | 10 | 0,97 s | 0,19 s | 5,1 |
| 854 × 480 | 50 | 10 | 4,85 s | 0,77 s | 6,3 |
| 854 × 480 | 100 | 10 | 9,62 s | 1,48 s | 6,5 |
| 854 × 480 | 200 | 10 | 19,53 s | 2,89 s | 6,8 |
| 854 × 480 | 10 | 50 | 1,05 s | 0,21 s | 5,0 |
| 854 × 480 | 50 | 50 | 5,02 s | 0,85 s | 5,9 |
| 854 × 480 | 100 | 50 | 9,95 s | 1,45 s | 6,9 |
| 854 × 480 | 200 | 50 | 19,80 s | 3,06 s | 6,5 |
| 1280 × 720 | 10 | 10 | 2,28 s | 0,37 s | 6,2 |
| 1280 × 720 | 50 | 10 | 10,94 s | 1,85 s | 5,9 |
| 1280 × 720 | 100 | 10 | 22,48 s | 3,21 s | 7,0 |
| 1280 × 720 | 200 | 10 | 44,16 s | 6,26 s | 7,1 |
| 1280 × 720 | 10 | 50 | 2,40 s | 0,37 s | 6,5 |
| 1280 × 720 | 50 | 50 | 11,24 s | 1,71 s | 6,6 |
| 1280 × 720 | 100 | 50 | 23,20 s | 3,40 s | 6,8 |
| 1280 × 720 | 200 | 50 | 46,15 s | 6,35 s | 7,3 |
| 1920 × 1080 | 10 | 10 | 4,97 s | 0,91 s | 5,5 |
| 1920 × 1080 | 50 | 10 | 24,88 s | 3,49 s | 7,1 |
| 1920 × 1080 | 100 | 10 | 49,64 s | 6,76 s | 7,3 |
| 1920 × 1080 | 200 | 10 | 97,57 s | 13,40 s | 7,3 |
| 1920 × 1080 | 10 | 50 | 5,30 s | 0,90 s | 5,9 |
| 1920 × 1080 | 50 | 50 | 25,38 s | 3,64 s | 7,0 |
| 1920 × 1080 | 100 | 50 | 50,35 s | 6,97 s | 7,2 |
| 1920 × 1080 | 200 | 50 | 100,41 s | 13,79 s | 7,3 |
| 2560 × 1440 | 10 | 10 | 9,13 s | 1,60 s | 5,7 |
| 2560 × 1440 | 50 | 10 | 44,08 s | 6,25 s | 7,1 |
| 2560 × 1440 | 100 | 10 | 88,23 s | 12,14 s | 7,3 |
| 2560 × 1440 | 200 | 10 | 173,71 s | 26,08 s | 6,7 |
| 2560 × 1440 | 10 | 50 | 9,56 s | 1,58 s | 6,1 |
| 2560 × 1440 | 50 | 50 | 45,47 s | 6,63 s | 6,9 |
| 2560 × 1440 | 100 | 50 | 89,47 s | 12,25 s | 7,3 |
| 2560 × 1440 | 200 | 50 | 178,43 s | 24,73 s | 7,2 |

**Messbedingungen:** Intel Core i7-10700 (8 Kerne / 16 Threads), Release-Build, 5 Aufwärmläufe vorweg, PNG-Speichern in der Zeit enthalten. Szene wie `tag07_VFov90.png`. 400 × 225 und 854 × 480: Median aus 3 Läufen, ab 1280 × 720 ein Lauf. Faktor = Zeit mit 1 Thread ÷ Zeit mit allen Kernen, bei Zeiten unter etwa 0,2 s nur grob. Wiederholen mit `dotnet run -c Release --project Raytracer -- --messung`.

**Prüfen:** Das Bild mit mehreren Threads muss aussehen wie mit einem (abgesehen vom Rauschen).

Zurück zur [Projektdokumentation](PROJEKTDOKUMENTATION.md#7-performance).

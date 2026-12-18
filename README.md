# Raytracer in C#: Meilenstein

Ein Raytracer in C# und .NET 10, entstanden nach *[Ray Tracing in One Weekend](https://raytracing.github.io/books/RayTracingInOneWeekend.html)* von Peter Shirley. Dieser Branch zeigt den **Meilenstein nach Tag 5**: Das Mindestziel des Projekts ist hier erreicht.

> **Der vollständige Stand** mit Glas, frei positionierbarer Kamera, Multithreading, Szenen aus JSON, Lichtquellen, Live-Vorschau und Animationen liegt auf dem Branch **[`raytracer-stretch-goals`](https://github.com/Mox1993/Raytracer_CBM/tree/raytracer-stretch-goals)**. Dort gibt es auch die [Projektdokumentation](https://github.com/Mox1993/Raytracer_CBM/blob/raytracer-stretch-goals/docs/PROJEKTDOKUMENTATION.md) über alle neun Tage.

![Meilenstein](Raytracer/renders/tag05_metall.png)

*Matte blaue Kugel, links Silber leicht unscharf, rechts Gold sehr unscharf, auf gelbem Boden.*

## Funktionen

- Kugeln und eine Welt aus mehreren Objekten
- Antialiasing über mehrere Samples pro Pixel
- Matte Oberflächen (Lambert) mit eigener Farbe (Albedo)
- Metall mit einstellbarer Unschärfe (Fuzz)
- Rekursive Strahlverfolgung, Gammakorrektur, kein Shadow Acne
- PNG-Ausgabe

## Starten

Voraussetzung ist das [.NET 10 SDK](https://dotnet.microsoft.com/download). Aus dem Hauptordner des Repositorys:

```bash
dotnet run --project Raytracer
```

Die Szene steht in `Raytracer/Program.cs`, das Bild landet in `Raytracer/renders/`.

## Fortschritt Tag für Tag

| Tag 1: Himmel | Tag 2: Normalen | Tag 3: Antialiasing | Tag 4: Matt | Tag 5: Metall |
| --- | --- | --- | --- | --- |
| ![](Raytracer/renders/tag01_himmel.png) | ![](Raytracer/renders/tag02_normalen.png) | ![](Raytracer/renders/tag03_b_antialiasing.png) | ![](Raytracer/renders/tag04_c_acne_fix_gamma2_fix.png) | ![](Raytracer/renders/tag05_metall.png) |

## Aufbau

Zwei Interfaces tragen das Projekt: `IHittable` für alles, was getroffen werden kann, und `IMaterial` für alles, was Licht streut. Neue Objekte und Materialien kommen dazu, ohne dass sich die Render-Schleife ändert.

| Datei | Aufgabe |
| --- | --- |
| `Program.cs` | Szene aufbauen, rendern, speichern |
| `Core/Camera.cs` | Strahlen erzeugen, Render-Schleife, Farbe pro Strahl |
| `Core/Ray.cs` | Strahl mit Ursprung und Richtung |
| `Core/HitRecord.cs` | Trefferdaten: Punkt, Normale, Abstand, Material |
| `Core/Sphere.cs`, `Core/HittableList.cs` | Kugel und Liste von Objekten |
| `Core/Lambertian.cs`, `Core/Metal.cs` | Materialien: matt und Metall |
| `Core/MathUtil.cs`, `Core/Interval.cs` | Zufallsvektoren und Hilfsfunktionen |

Der genaue Stand des Meilensteins ist mit dem Tag [`meilenstein-tag5`](https://github.com/Mox1993/Raytracer_CBM/tree/meilenstein-tag5) markiert.

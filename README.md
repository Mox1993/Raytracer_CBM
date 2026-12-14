# Raytracer in C#

Ein Raytracer in C#, gebaut nach *Ray Tracing in One Weekend* von Peter Shirley. Ein Projekt über zwei Wochen.

![Tag 6](Raytracer/renders/tag06_glas.png)

*Tag 6: links eine hohle Glaskugel, in der Mitte eine matte blaue Kugel, rechts eine fast matte Goldkugel.*

## Starten

Voraussetzung ist das .NET 10 SDK. Aus dem Repo-Root:

```
dotnet run --project Raytracer
```

Das Bild landet in `Raytracer/renders/`, den Dateinamen legt `Program.cs` fest. Der Pfad ist relativ, deshalb funktioniert der Aufruf nur aus dem Repo-Root.

Hinweis: Mit `-c Release` bricht der Build ab, weil SixLabors.ImageSharp dort eine Lizenz verlangt. Im Standard-Modus (Debug) erscheint nur eine Warnung.

## Stand

- Kugeln und eine Welt aus mehreren Objekten
- Antialiasing (100 Samples pro Pixel)
- Matte Oberflächen (Lambert) mit eigener Farbe (Albedo)
- Metall mit einstellbarer Unschärfe (Fuzz)
- Glas mit Brechung, Totalreflexion und Schlick-Näherung, auch als hohle Kugel
- PNG-Ausgabe mit Gamma-Korrektur

## Ausblick

- Frei positionierbare Kamera mit Tiefenunschärfe
- Multithreading

## Aufbau

Zwei Interfaces tragen das Projekt: `IHittable` für alles, was getroffen werden kann, und `IMaterial` für alles, was Licht streut. Neue Objekte und Materialien kommen dazu, ohne dass sich die Render-Schleife ändert.

| Datei | Aufgabe |
| --- | --- |
| `Program.cs` | Szene aufbauen, rendern, speichern |
| `Core/Camera.cs` | Strahlen erzeugen, Render-Schleife, Farbe pro Strahl |
| `Core/Ray.cs` | Strahl mit Ursprung und Richtung |
| `Core/HitRecord.cs` | Trefferdaten: Punkt, Normale, Abstand, Material |
| `Core/Sphere.cs`, `Core/HittableList.cs` | Kugel und Liste von Objekten |
| `Core/Lambertian.cs`, `Core/Metal.cs`, `Core/Dielectric.cs` | Materialien: matt, Metall, Glas |
| `Core/MathUtil.cs`, `Core/Interval.cs` | Zufallsvektoren, Brechung und Hilfsfunktionen |

Die Bilder in `Raytracer/renders/` zeigen den Fortschritt Tag für Tag.

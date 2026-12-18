# Raytracer in C#

Ein Pfad-Raytracer in C# und .NET 10, entstanden nach *[Ray Tracing in One Weekend](https://raytracing.github.io/books/RayTracingInOneWeekend.html)* von Peter Shirley und um eigene Funktionen erweitert. Szenen werden als JSON beschrieben, als PNG gerendert oder in einem Live-Fenster mit der Tastatur erkundet.

![Finale Szene](Raytracer/renders/tag08_final.png)

## Funktionen

- **Materialien:** matt (Lambert), Metall mit einstellbarer Unschärfe, Glas mit Brechung, Totalreflexion und Schlick-Näherung, Schachbrettmuster, selbstleuchtende Lichtquellen
- **Objekte:** Kugeln und unendliche Ebenen
- **Kamera:** frei positionierbar mit Blickwinkel und Tiefenunschärfe
- **Bildqualität:** Antialiasing über mehrere Samples pro Pixel, Gammakorrektur
- **Tempo:** Multithreading über alle Kerne, etwa Faktor 7 auf einem 8-Kern-Prozessor
- **Szenen aus JSON:** Kamera, Materialien und Objekte in einer lesbaren Datei, Kommentare erlaubt
- **Live-Vorschau:** Fenster mit progressivem Rendern, Steuerung per Tastatur

## Galerie

| | | |
| --- | --- | --- |
| ![Atom](Raytracer/renders/Ideen/atom.png) | ![Billard](Raytracer/renders/Ideen/billard.png) | ![Spiegelkabinett](Raytracer/renders/Ideen/spiegelkabinett.png) |
| ![Seifenblasen](Raytracer/renders/Ideen/seifenblasen.png) | ![Synthwave](Raytracer/renders/Ideen/synthwave.png) | ![Tiefsee](Raytracer/renders/Ideen/tiefsee.png) |

## Schnellstart

Voraussetzung ist das [.NET 10 SDK](https://dotnet.microsoft.com/download). Alle Befehle laufen aus dem Hauptordner des Repositorys, weil die Pfade relativ dazu sind.

```bash
git clone https://github.com/Mox1993/Raytracer_CBM.git
cd Raytracer_CBM
dotnet run -c Release --project Raytracer
```

Ohne Parameter wird `Raytracer/Scenes/JSON_Files/demo.json` gerendert. Das Bild landet unter `Raytracer/renders/demo.png`.

## Verwendung

```bash
# Eine bestimmte Szene rendern, Ausgabedatei optional
dotnet run -c Release --project Raytracer -- Raytracer/Scenes/JSON_Files/billard.json
dotnet run -c Release --project Raytracer -- Raytracer/Scenes/JSON_Files/billard.json bilder/billard.png

# Szene im Live-Fenster öffnen
dotnet run -c Release --project Raytracer -- Raytracer/Scenes/JSON_Files/sonnensystem.json --live

# Finale Szene (viele Zufallskugeln) neu erzeugen
dotnet run --project Raytracer -- --generate-final

# Renderzeiten messen
dotnet run -c Release --project Raytracer -- --messung
```

### Steuerung der Live-Vorschau

| Taste | Wirkung |
| --- | --- |
| W / A / S / D | vor, links, zurück, rechts |
| ← / → | nach links oder rechts drehen |
| ↑ / ↓ | nach oben oder unten neigen |
| R | Farben neu würfeln |
| + / − | Lichtquellen heller oder dunkler |
| * | Blickwinkel umschalten (20°, 45°, 90°) |

Direkt nach einer Bewegung ist das Bild verrauscht. Steht die Kamera still, wird es mit jedem Durchgang glatter.

## Eigene Szenen

Eine Szene besteht aus Kamera, benannten Materialien und Objekten, die per Name auf ein Material verweisen. Vektoren und Farben werden als `[x, y, z]` geschrieben, Farben von 0 bis 1.

```jsonc
{
  "camera": {
    "imageWidth": 800, "samplesPerPixel": 100, "maxDepth": 50,
    "vfov": 20, "lookFrom": [-2, 2, 1], "lookAt": [0, 0, -1],
    "defocusAngle": 10, "focusDist": 3.4
  },
  "materials": {
    "boden": { "type": "checker",    "albedo": [0.8, 0.8, 0.0], "feld": 0.5 },
    "matt":  { "type": "lambertian", "albedo": [0.1, 0.2, 0.5] },
    "glas":  { "type": "dielectric", "refractionIndex": 1.5 },
    "gold":  { "type": "metal",      "albedo": [0.8, 0.6, 0.2], "fuzz": 0.3 },
    "lampe": { "type": "diffuseLight", "emit": [4, 4, 4] }
  },
  "objects": [
    { "type": "plane",  "point": [0, -0.5, 0], "normal": [0, 1, 0], "material": "boden" },
    { "type": "sphere", "center": [ 0, 0, -1.2], "radius": 0.5, "material": "matt" },
    { "type": "sphere", "center": [-1, 0, -1  ], "radius": 0.5, "material": "glas" },
    { "type": "sphere", "center": [ 1, 0, -1  ], "radius": 0.5, "material": "gold" }
  ]
}
```

| Material | Felder |
| --- | --- |
| `lambertian` | `albedo` |
| `metal` | `albedo`, `fuzz` (0 = Spiegel, 1 = sehr unscharf) |
| `dielectric` | `refractionIndex` (Glas 1,5, Wasser 1,33) |
| `checker` | `albedo`, `albedo2` (dunkle Felder), `feld` (Kantenlänge) |
| `diffuseLight` | `emit` (Werte über 1 leuchten heller) |

Weitere Kamera-Felder: `aspectRatio`, `vUp`, `skyColor` und `skyStrength` (0 = schwarzer Himmel, sinnvoll für Szenen mit Lampen). Beispiele für alle Möglichkeiten liegen in `Raytracer/Scenes/JSON_Files/`.

## Aufbau

Zwei Interfaces tragen das Projekt: `IHittable` für alles, was getroffen werden kann, und `IMaterial` für alles, was Licht streut oder aussendet. Neue Objekte und Materialien kommen dazu, ohne dass sich die Render-Schleife ändert.

```
Raytracer/
├── Program.cs              Einstieg: Parameter lesen, Szene laden, rendern
├── Core/                   Strahl, Kamera, Objekte, Materialien
│   ├── Camera.cs           Strahlen erzeugen, Render-Schleife, Farbe pro Strahl
│   ├── Sphere.cs, Plane.cs, HittableList.cs
│   └── Lambertian.cs, Metal.cs, Dielectric.cs, Checker.cs, DiffuseLight.cs
├── Preview/LivePreview.cs  Live-Fenster mit Raylib-cs
├── Scenes/                 JSON-Loader, Generator für die finale Szene, Beispielszenen
└── renders/                gerenderte Bilder
```

## Dokumentation

- [Projektdokumentation](docs/PROJEKTDOKUMENTATION.md): Entstehung Tag für Tag, Mathematik, Architektur und Fazit
- [Code-Dokumentation](docs/CODE_DOKUMENTATION.md): jede Datei Abschnitt für Abschnitt erklärt
- [Klassendiagramm](docs/klassendiagramm.png)
- [Messreihe](docs/MESSUNG.md): Renderzeiten mit 1 Thread und allen Kernen

## Abhängigkeiten

- [SixLabors.ImageSharp](https://github.com/SixLabors/ImageSharp) 3.1 für die PNG-Ausgabe
- [Raylib-cs](https://github.com/raylib-cs/raylib-cs) 8.1 für das Vorschaufenster

## Danksagung

Grundlage ist die Buchreihe *[Ray Tracing in One Weekend](https://raytracing.github.io/)* von Peter Shirley, Trevor David Black und Steve Hollasch.

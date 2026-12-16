# Raytracer in C# – Projektplan (2 Wochen)

Dec 7, 2026 · @Max Augustin

## Ziel und Rahmen

In 10 Arbeitstagen entsteht ein Raytracer in C#, der eine Szene mit matten, metallischen und gläsernen Kugeln als PNG rendert. Tag 10 ist für die Präsentation reserviert.

- **Mindestziel (bis Tag 5):** mehrere Kugeln, Antialiasing, matte und metallische Oberflächen, PNG-Ausgabe
- **Wunschziel (bis Tag 9):** Glas, frei positionierbare Kamera mit Tiefenunschärfe, Multithreading, Szene aus JSON
- **Bonus, nur bei Zeit:** Ebenen, Kommandozeilen-Parameter, Fortschrittsanzeige, Live-Vorschau mit Pfeiltasten (Bonus-Tag 7)

| Bereich | Wahl | Grund |
| --- | --- | --- |
| Projekt | .NET 8 oder neuer, Konsolenanwendung | Keine GUI nötig, schnell testbar |
| Vektoren | `System.Numerics.Vector3` | SIMD-beschleunigt, `Dot`, `Cross`, `Normalize`, `Reflect` schon vorhanden |
| Bildausgabe | erst PPM, dann PNG mit SixLabors.ImageSharp | PPM ist in 10 Zeilen geschrieben, ImageSharp läuft plattformunabhängig |
| Szenen | `System.Text.Json` | In .NET enthalten |
| Versionierung | Git und GitHub | Fortschritt lässt sich Tag für Tag zeigen |
| Leitfaden | *Ray Tracing in One Weekend* (Peter Shirley) | Kostenlos, Kapitel passen fast 1:1 zu den Tagen |

**Arbeitsweise für jeden Tag:**

- Jeden Tag mit einem gespeicherten Bild abschließen, z. B. `renders/tag03_antialiasing.png`. Die Bilderreihe ist später der rote Faden der Präsentation.
- Mindestens einmal am Tag committen, ein Feature pro Commit.
- 2–3 Sätze Tagesprotokoll: Was lief, was hakte, wie gelöst. Das liefert den Fazit-Teil der Präsentation.
- Testrender klein halten (400 × 225 Pixel, 10 Samples), groß wird nur am Ende gerendert.

&#91;embedded content: Ablauf · 10 Arbeitstage, 1 Meilenstein\]

Woche 1 endet mit dem Mindestziel, Woche 2 baut darauf auf. Ab Tag 9 wird nur noch gerendert, aufgeräumt und geprobt.

## Projektstruktur

Zwei Interfaces tragen das ganze Projekt: `IHittable` für alles, was getroffen werden kann, und `IMaterial` für alles, was Licht streut. Neue Objekte und Materialien kommen dazu, ohne dass die Render-Schleife sich ändert.

```
Raytracer/
├── Program.cs            // Szene laden, rendern, speichern
├── Core/
│   ├── Ray.cs            // readonly struct: Origin, Direction, At(t)
│   ├── HitRecord.cs      // struct: Point, Normal, T, FrontFace, Material
│   ├── Interval.cs       // gültiger Bereich für t (Min, Max)
│   └── MathUtil.cs       // Zufallsvektoren, Refract, Hilfsfunktionen
├── Geometry/
│   ├── IHittable.cs
│ 7  ├── Sphere.cs
│   ├── HittableList.cs
│   └── Plane.cs          // optional
├── Materials/
│   ├── IMaterial.cs
│   ├── Lambertian.cs     // matt
│   ├── Metal.cs
│   └── Dielectric.cs     // Glas
├── Rendering/
│   ├── Camera.cs         // Strahlen erzeugen, Render-Schleife
│   └── ImageWriter.cs    // PPM und PNG
├── Preview/
│   └── LivePreview.cs    // Bonus: Fenster, Pfeiltasten, progressives Rendern
├── Scenes/
│   ├── SceneLoader.cs
│   └── final.json
└── renders/              // ein Bild pro Tag
```

Die beiden Interfaces:

```csharp
public interface IHittable
{
    bool Hit(in Ray ray, Interval rayT, out HitRecord rec);
}

public interface IMaterial
{
    bool Scatter(in Ray rayIn, in HitRecord rec,
                 out Vector3 attenuation, out Ray scattered);
}
```

**Designentscheidungen, die du in der Präsentation begründen kannst:**

- `Ray` und `HitRecord` sind `struct`s: Pro Bild entstehen Millionen davon. Als `class` würde der Garbage Collector ständig aufräumen.
- Materialien sind `class`es: Mehrere Kugeln teilen sich dasselbe Material über eine Referenz.
- Farben sind ebenfalls `Vector3` (R, G, B von 0 bis 1). So funktioniert Farbmischung mit derselben Mathe wie Richtungen.
- `in`-Parameter vermeiden Kopien großer Structs.

## Woche 1: Grundlagen bis zum Mindestziel

Am Ende von Woche 1 rendert der Raytracer matte und metallische Kugeln mit glatten Kanten. Das entspricht etwa Kapitel 1–10 von *Ray Tracing in One Weekend*.

### Tag 1 – Setup und erstes Bild

- [x] Git-Repo anlegen, `dotnet new console`, `.gitignore` für `bin/` und `obj/`
- [x] Kapitel 1–4 des Buchs lesen
- [x] PPM-Ausgabe schreiben (Textformat `P3`) und einen Farbverlauf rendern
- [x] ImageSharp per NuGet einbinden und als PNG speichern
- [x] `Ray` als `readonly struct` mit `At(t) = Origin + t * Direction`
- [x] Hintergrund: Farbverlauf von Weiß nach Hellblau, abhängig von der y-Richtung des Strahls

**Bild des Tages:** `tag01_himmel.png`, ein Himmelsverlauf.

### Tag 2 – Kamera und erste Kugel

- [x] Einfache Kamera: Seitenverhältnis 16:9, Viewport vor der Kamera, für jedes Pixel einen Strahl erzeugen
- [x] Schnitt Strahl–Kugel über die quadratische Gleichung (Formel unter *Ressourcen*)
- [x] Erst Treffer rot einfärben, dann die Normale als Farbe ausgeben: `0.5f * (n + Vector3.One)`

**Bild des Tages:** `tag02_normalen.png`, eine bunte Kugel vor dem Himmel.

**Achtung:** Bildzeilen laufen von oben nach unten, die y-Achse der Szene von unten nach oben. Steht das Bild auf dem Kopf, liegt es daran.

### Tag 3 – Mehrere Objekte und Antialiasing

- [x] `IHittable`, `HitRecord` und `Interval` anlegen
- [x] `HittableList`: alle Objekte prüfen, der nächste Treffer gewinnt (das obere t-Limit schrumpft mit jedem Treffer)
- [x] Innen oder außen: `FrontFace` aus dem Vorzeichen von `Dot(D, n)`, Normale immer gegen den Strahl drehen
- [x] Render-Code in die Klasse `Camera` verschieben
- [x] Antialiasing: mehrere Strahlen pro Pixel mit zufälligem Versatz, Farben mitteln

**Bild des Tages:** `tag03_antialiasing.png`, eine Kugel auf einer großen „Boden“-Kugel mit glatten Kanten.

### Tag 4 – Matte Oberflächen

- [x] Zufallsvektor auf der Einheitskugel (Punkt im Würfel würfeln, bis er in der Kugel liegt, dann normalisieren)
- [x] Diffuse Streuung nach Lambert: neue Richtung = Normale + Zufallsvektor
- [x] Rekursion mit `maxDepth` (z. B. 10 beim Testen, 50 am Ende), bei Abbruch Schwarz zurückgeben
- [x] Shadow Acne beheben: t-Bereich erst ab `0.001` statt `0`
- [x] Gammakorrektur (Wurzel pro Farbkanal) und Werte auf 0–1 begrenzen

**Bild des Tages:** `tag04_diffus.png`, graue matte Kugeln mit weichen Schatten.

### Tag 5 – Materialien und Meilenstein

- [x] `IMaterial` anlegen, Material im `HitRecord` mitgeben
- [x] `Lambertian` mit Albedo-Farbe
- [x] `Metal` mit `Vector3.Reflect` und einem Fuzz-Wert für unscharfe Spiegelung
- [x] Szene: drei Kugeln (matt, Metall, unscharfes Metall) auf farbigem Boden
- [x] README mit erstem Bild, Zwischenstand committen
- [x] Rest des Tages: Rückstand aus Tag 1–4 aufholen

**Bild des Tages:** `tag05_metall.png`. **Meilenstein: Mindestziel erreicht.** Läuft es hier deutlich hinterher, gilt ab sofort die Kürzungsliste unter *Stolperfallen*.

## Woche 2: Glas, Kamera, Performance, Abschluss

In Woche 2 kommen Glas, eine echte Kamera und Multithreading dazu. Ab Tag 9 kommen keine neuen Features mehr dazu.

### Tag 6 – Glas

- [x] `Dielectric` mit Brechungsindex (Glas: 1.5)
- [x] Eigene `Refract`-Funktion nach Snellius schreiben (`System.Numerics` hat keine)
- [x] Totalreflexion: Ist `ratio * sinθ > 1`, wird reflektiert statt gebrochen
- [x] Schlick-Näherung: mit Wahrscheinlichkeit R reflektieren, sonst brechen
- [x] Luftblase in Glas: innere Kugel mit Brechungsindex 1/1.5

**Bild des Tages:** `tag06_glas.png`, Glas, Metall und matt nebeneinander.

**Kein Bug:** Eine volle Glaskugel zeigt die Szene auf dem Kopf. Das ist physikalisch korrekt.

### Tag 7 – Kamera

- [x] Vertikaler Blickwinkel (FOV) über `tan(θ/2)`
- [x] `lookFrom`, `lookAt`, `vUp` → Kamera-Basis u, v, w über das Kreuzprodukt
- [x] Tiefenunschärfe: Strahlen starten zufällig in einer Linsenscheibe (`defocusAngle`, `focusDist`)

**Bild des Tages:** `tag07_kamera.png`, dieselbe Szene schräg von oben, vordere Kugel unscharf.

### Bonus-Tag 7 – Live-Vorschau mit Pfeiltasten

Die Szene erscheint in einem Fenster, und mit den Pfeiltasten bewegst du die Kamera. Es geht nicht um flüssige 30 fps: Ruckeln ist in Ordnung, wichtig ist nur, wie die Szene von der neuen Position aussieht. Der Trick heißt **progressives Rendern**: Nach jeder Bewegung kommt sofort ein grobes Bild mit 1 Sample pro Pixel, danach wird es Durchgang für Durchgang schärfer, bis du die nächste Taste drückst.

**Bausteine:**

- Fenster und Tasten: [Raylib-cs](https://github.com/raylib-cs/raylib-cs) (NuGet `Raylib-cs`, Version 8.x läuft mit .NET 10). Kein Fenster-Framework, nur eine Schleife: Tasten lesen → rechnen → Bild zeigen.
- Die Tag-7-Kamera bleibt, wie sie ist. Eine Taste ändert nur `LookFrom` und `LookAt`, danach wird `Initialize()` neu aufgerufen.
- Statt `Render(world, path)`, das ein PNG speichert, gibt es `RenderPass(world, puffer)`: ein Durchgang mit 1 Sample pro Pixel, der in einen `Vector3[]`-Puffer **aufaddiert**. Das Bild ist dann `puffer[k] / anzahlDurchgänge`, genau wie das Mitteln beim Antialiasing an Tag 3, nur über mehrere Bilder verteilt.
- `Parallel.For` über die Bildzeilen wird hier vorgezogen. Tag 8 misst dann nur noch und baut dasselbe in `Render` ein.
- `ImageSharp` bleibt unverändert auf 3.1.12 und wird nur für `Render(world, path)` gebraucht.

**Schritt 1 – Raylib-cs einbinden und ein leeres Fenster öffnen**

- [ ] `dotnet add Raytracer package Raylib-cs` (die `ImageSharp`-Zeile in der `.csproj` nicht anfassen)
- [ ] Neue Datei `Raytracer/Preview/LivePreview.cs` mit einer statischen Methode `Run(IHittable world, Camera camera)`
- [ ] Darin die Grundschleife: Fenster öffnen, solange es offen ist zeichnen, am Ende schließen

```csharp
Raylib.InitWindow(960, 540, "Raytracer – Live-Vorschau");
while (!Raylib.WindowShouldClose()) {
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    // Schritt 4: Bild zeichnen
    Raylib.EndDrawing(); }
Raylib.CloseWindow();
```

- [ ] In `Program.cs` umschalten: mit `dotnet run -- --live` startet die Vorschau, ohne Parameter wird wie bisher das PNG gerendert (`args.Contains("--live")`)

**Achtung:** Raylib-cs und ImageSharp haben beide eine Klasse `Color` und eine Klasse `Image`. Deshalb in `LivePreview.cs` nur `using Raylib_cs;` schreiben und kein ImageSharp, in `Camera.cs` umgekehrt.

**Schritt 2 – Kamera für die Vorschau öffnen**

- [ ] `Initialize()` von `private` auf `public` stellen, damit die Vorschau es nach jeder Bewegung aufrufen kann
- [ ] Die berechnete Bildhöhe nach außen geben: `public int ImageHeight => _imageHeight;`
- [ ] Die Umrechnung „linear → Gamma → 0–255“ aus `Render` in eine eigene Methode ziehen, z. B. `public static (byte R, byte G, byte B) ToBytes(Vector3 color)`. `Render` und die Vorschau nutzen dann dieselbe Umrechnung, und `Render` liefert weiter dasselbe Bild.

**Prüfen:** `dotnet run` ohne `--live` erzeugt danach exakt das gleiche PNG wie vorher.

**Schritt 3 – `RenderPass`: ein Durchgang in einen Puffer**

- [ ] Neue Methode in `Camera`: `public void RenderPass(IHittable world, Vector3[] accum)`
- [ ] Ein Strahl pro Pixel (`GetRay(i, j)` + `RayColor`), Ergebnis auf `accum[j * ImageWidth + i]` **addieren**, nicht zuweisen
- [ ] Die äußere Schleife über `j` durch `Parallel.For(0, _imageHeight, j => { ... })` ersetzen. Jede Zeile schreibt nur in ihre eigenen Pufferstellen, deshalb braucht es kein `lock`.
- [ ] `Initialize()` wird hier **nicht** aufgerufen. Das macht die Vorschau nur, wenn sich die Kamera bewegt hat.

**Warum das sicher ist:** `GetRay` nutzt schon `Random.Shared` (thread-sicher), und während eines Durchgangs ändert niemand die Kamera, weil Tasten erst zwischen zwei Durchgängen gelesen werden.

**Schritt 4 – Puffer ins Fenster bringen**

- [ ] Vorschau-Kamera klein halten: `ImageWidth = 320` (ergibt 320 × 180), `MaxDepth = 10`, `DefocusAngle = 0` (die Fokusebene wandert beim Laufen nicht mit, unscharf wäre also fast alles)
- [ ] Puffer anlegen: `var accum = new Vector3[w * h];` und `var pixels = new Color[w * h];` plus ein Zähler `int passes = 0;`
- [ ] Einmal eine Textur in Bildgröße erzeugen: `Raylib.GenImageColor(w, h, Color.Black)` → `Raylib.LoadTextureFromImage(...)` → `Raylib.UnloadImage(...)`
- [ ] Pro Schleifendurchlauf: `camera.RenderPass(world, accum); passes++;`, dann für jedes Pixel `accum[k] / passes` → `Camera.ToBytes` → `pixels[k] = new Color(r, g, b, (byte)255);` und `Raylib.UpdateTexture(texture, pixels);`
- [ ] Hochskaliert zeichnen: `Raylib.DrawTexturePro(texture, quelle, ziel, Vector2.Zero, 0f, Color.White)` mit `quelle = new Rectangle(0, 0, w, h)` und `ziel = new Rectangle(0, 0, 960, 540)`. Mit `Raylib.SetTextureFilter(texture, TextureFilter.Point)` bleiben die Pixel kantig statt verschwommen.
- [ ] Info-Zeile oben links: `Raylib.DrawText($"Samples: {passes}", 10, 10, 20, Color.White);`

**Prüfen:** Ohne Tastendruck wird das Bild sichtbar ruhiger, das Rauschen sinkt mit der Wurzel der Durchgänge. Ab etwa 100 Durchgängen (`passes < maxPasses`) nicht weiter rechnen, sonst läuft der Lüfter ohne sichtbaren Gewinn.

**Schritt 5 – Pfeiltasten bewegen die Kamera**

- [ ] Vor jedem Durchgang Tasten lesen. `Raylib.IsKeyDown(KeyboardKey.Up)` gilt, solange die Taste gedrückt ist.
- [ ] Blickrichtung und Abstand merken: `var forward = Vector3.Normalize(LookAt - LookFrom);`
- [ ] ↑ / ↓: vorwärts / rückwärts gehen, `LookFrom` **und** `LookAt` um `± schritt * forward` verschieben (sonst dreht sich die Kamera statt zu laufen)
- [ ] ← / →: um die Hochachse drehen. Die Blickrichtung mit `Vector3.Transform(forward, Quaternion.CreateFromAxisAngle(VUp, winkel))` drehen und `LookAt = LookFrom + abstand * neueRichtung` setzen. `LookFrom` bleibt stehen.
- [ ] Optional: `W` / `S` hoch und runter (beide Punkte um `± schritt * VUp`), `+` / `-` für `Vfov` (Zoom)
- [ ] Hat sich etwas geändert: `camera.Initialize(); Array.Clear(accum); passes = 0;`. Ohne das Zurücksetzen verschmiert das alte Bild mit dem neuen.
- [ ] Schrittweite und Winkel mit `Raylib.GetFrameTime()` malnehmen, dann bewegt sich die Kamera gleich schnell, egal wie lange ein Durchgang dauert. Startwerte: 1.5 Einheiten und 60° pro Sekunde.

**Achtung:** Nie genau senkrecht nach oben oder unten schauen. Ist die Blickrichtung parallel zu `VUp`, ist `Cross(VUp, w)` der Nullvektor, `Normalize` liefert NaN und das Bild wird schwarz. Mit ← / → um die Hochachse kann das nicht passieren, beim optionalen Hoch-/Runterneigen schon.

**Schritt 6 – Ansicht festhalten**

- [ ] Taste `C`: aktuelle `LookFrom`, `LookAt` und `Vfov` in der Konsole ausgeben, fertig zum Einfügen in `Program.cs`
- [ ] Taste `P`: `Raylib.TakeScreenshot("tag07_bonus_live.png")` speichert das Fenster als Bild
- [ ] Optional: Taste `Enter` rendert die aktuelle Ansicht groß mit `camera.Render(world, path)` (vorher `ImageWidth` und `SamplesPerPixel` hochsetzen, danach zurück und `Initialize()`). Das Fenster friert so lange ein, das ist in Ordnung.

**Schritt 7 – Aufräumen und committen**

- [ ] Kurze Bedienhilfe im Fenster oder in der README: „Pfeile: gehen/drehen, W/S: hoch/runter, C: Position ausgeben, P: Screenshot“
- [ ] README: Abschnitt „Live-Vorschau“ mit `dotnet run --project Raytracer -- --live`
- [ ] Ein Commit pro Schritt, z. B. „Raylib-Fenster“, „RenderPass mit Akkumulator“, „Pfeiltasten“

**Bild des Tages:** `tag07_bonus_live.png`, ein Screenshot der Vorschau, am besten zusätzlich ein kurzes Bildschirmvideo vom Herumlaufen für die Präsentation.

**Kein Bug:** Direkt nach einer Bewegung ist das Bild stark verrauscht. Das ist der 1-Sample-Durchgang. Steht die Kamera still, wird es von selbst glatter.

### Tag 8 – Performance und Szenen

- [x] Renderzeit mit `Stopwatch` messen (1 Thread) als Ausgangswert
- [x] `Parallel.For` über die Bildzeilen, jede Zeile schreibt in ihren eigenen Bereich eines `Vector3[]`-Puffers
- [x] `Random.Shared` statt `new Random()` (thread-sicher)
- [x] Mit allen Kernen messen, Ergebnisse in die Messtabelle unten eintragen
- [ ] Fortschrittsanzeige über `Interlocked.Increment` (fertige Zeilen zählen)
- [x] `SceneLoader`: JSON → Kugeln, Materialien, Kamera
- [x] Abends: Finalrender starten (siehe Tag 9)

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

### Tag 9 – Finale Szene und Aufräumen

- [x] Finale Szene als JSON: viele kleine zufällige Kugeln und drei große (matt, Glas, Metall), wie auf dem Titelbild des Buchs
- [x] Erst klein testen, dann groß rendern (1920 × 1080, 100–500 Samples). Das kann Stunden dauern, deshalb schon am Abend von Tag 8 starten.
- [ ] Code aufräumen: Namen, Kommentare, feste Zahlen als Konstanten
- [ ] README: Bauen, Ausführen, Beispielbild
- [ ] Optional: Ebene (`Plane`), Kommandozeilen-Parameter für Auflösung, Samples und Szene

**Bild des Tages:** `tag09_final.png`, das Titelbild der Präsentation.

### Tag 10 – Präsentation

- [ ] Folien fertigstellen (Aufbau im nächsten Abschnitt)
- [ ] Demo-Szene vorbereiten, die in unter 30 Sekunden rendert
- [ ] Probedurchlauf mit Uhr
- [ ] Backup: alle Bilder und ein Screen-Video der Demo lokal und auf einem USB-Stick

## Präsentation

Das Herzstück ist die Bilderreihe von Tag 1 bis Tag 9. Die Zeiten unten gehen von etwa 18 Minuten aus und lassen sich an die Vorgabe des Kurses anpassen.

1. **Was ist Raytracing?** Eine Skizze: Kamera → Pixel → Strahl → Objekt → Licht. (2 Min.)
2. **Bilderreihe:** pro Tag ein Bild und ein Satz dazu, was neu ist. (4 Min.)
3. **Mathe:** Schnitt Strahl–Kugel und Reflexion, je eine Folie mit Skizze. (3 Min.)
4. **Architektur:** Klassendiagramm mit `IHittable` und `IMaterial`, warum `struct` und warum `class`. (3 Min.)
5. **Performance:** die Messtabelle von Tag 8, Faktor durch Multithreading. (2 Min.)
6. **Live-Demo:** Demo-Szene rendern, dabei einen Wert in der JSON ändern. (2 Min.)
7. **Fazit:** 2–3 Probleme und wie du sie gelöst hast, Ausblick (Dreiecke, Texturen, BVH). (2 Min.)

**Backup:** Scheitert die Live-Demo, zeigst du das Screen-Video von Tag 10.

**Fragen, auf die du eine Antwort parat haben solltest:**

- Warum ist das Bild verrauscht, und wie wird es besser? (Mehr Samples, Rauschen sinkt mit der Wurzel der Sample-Zahl.)
- Wie viele Strahlen braucht ein Bild? (Breite × Höhe × Samples × Tiefe, maximal)
- Warum `float` statt `double`? (`Vector3` ist `float`-basiert und SIMD-schnell, die Genauigkeit reicht mit dem 0.001-Abstand.)
- Warum `struct` für `Ray`? (Keine Heap-Allokation, kein Garbage Collector.)
- Was ist der Unterschied zu Rasterisierung in Spielen? (Rasterisierung projiziert Dreiecke auf den Bildschirm, Raytracing verfolgt Strahlen pro Pixel.)

## Stolperfallen und Puffer

Die meisten Fehler im Raytracer zeigen sich nicht als Exception, sondern als seltsames Bild. Diese Tabelle ordnet die typischen Symptome ihren Ursachen zu.

| Symptom | Ursache | Lösung |
| --- | --- | --- |
| Bild komplett schwarz | Farbwerte nicht auf 0–255 skaliert oder `maxDepth` = 0 | Vor der Ausgabe × 255, Tiefe prüfen |
| Schwarze Pünktchen auf Flächen | Shadow Acne: Strahl trifft die eigene Oberfläche erneut | t-Bereich ab `0.001` |
| Bild zu dunkel | Gammakorrektur fehlt | Wurzel pro Farbkanal |
| Bild steht auf dem Kopf | Bildzeilen laufen nach unten, y-Achse nach oben | y beim Erzeugen des Strahls umdrehen |
| Kugel ist eiförmig | Seitenverhältnis von Viewport und Bild passen nicht | Viewport-Breite = Höhe × (Bildbreite / Bildhöhe) |
| Glas schwarz oder falsch | Brechungsverhältnis vertauscht | `ratio = FrontFace ? 1 / η : η` |
| Einzelne weiße oder schwarze Ausreißer | NaN durch Normalisieren eines Nullvektors | Bei Lambert: Richtung ≈ 0 → Normale nehmen |
| Mit mehreren Threads langsamer | `lock` pro Pixel oder geteiltes `new Random()` | `Random.Shared`, Zeilen ohne Lock in eigene Pufferbereiche |
| Starkes Rauschen | Zu wenige Samples | Samples erhöhen (nur für Finalrender) |
| Live-Vorschau verschmiert beim Bewegen | Akkumulator nach Kamerabewegung nicht geleert | `Initialize()`, `Array.Clear(accum)`, Zähler auf 0 |
| Live-Vorschau plötzlich schwarz | Blickrichtung parallel zu `VUp`, Kreuzprodukt = 0 → NaN | Nicht senkrecht hoch/runter schauen, Neigung begrenzen |
| `Color` oder `Image` ist mehrdeutig | Raylib-cs und ImageSharp haben gleichnamige Typen | Pro Datei nur eine der beiden Bibliotheken per `using` einbinden |

**Debugging-Tipps:**

- Klein rendern: 200 × 112 Pixel, 4 Samples, Tiefe 5. Das dauert Sekunden statt Minuten.
- Einzelnes Pixel debuggen: Breakpoint mit Bedingung, z. B. `x == 100 && y == 50`.
- Zwischenwerte als Farbe ausgeben: Normalen, t-Werte, Anzahl der Treffer.
- Ein Feature pro Commit, damit du jederzeit zum letzten funktionierenden Stand zurückkannst.

**Kürzen bei Zeitnot, in dieser Reihenfolge:**

1. JSON-Szenen streichen, die Szene bleibt im Code
2. Fortschrittsanzeige streichen
3. Tiefenunschärfe streichen (Kamera mit FOV und `lookAt` bleibt)

Nicht streichen: Bilderreihe und Multithreading-Messung. Beides kostet wenig und trägt einen großen Teil der Präsentation.

## Formeln und Ressourcen

Alle Formeln, die der Raytracer braucht. O ist der Startpunkt des Strahls, D seine Richtung, n die Normale (Länge 1).

**Strahl (Tag 1)**

```latex
P(t) = O + t \cdot D
```

**Schnitt Strahl–Kugel (Tag 2)**, Mittelpunkt C, Radius r. Kein Treffer, wenn die Diskriminante negativ ist.

```latex
\vec{oc} = C - O,\quad a = D \cdot D,\quad h = D \cdot \vec{oc},\quad c = \vec{oc} \cdot \vec{oc} - r^2 \\
\Delta = h^2 - a c,\qquad t = \frac{h - \sqrt{\Delta}}{a}\quad(\text{sonst } \tfrac{h + \sqrt{\Delta}}{a})
```

**Normale der Kugel (Tag 2)**

```latex
n = \frac{P - C}{r}
```

**Gammakorrektur (Tag 4)**

```latex
c_{\text{aus}} = \sqrt{c_{\text{linear}}}
```

**Reflexion (Tag 5)**, entspricht `Vector3.Reflect(v, n)`

```latex
r = v - 2\,(v \cdot n)\, n
```

**Brechung (Tag 6)**, η/η' ist das Verhältnis der Brechungsindizes, v normalisiert

```latex
\cos\theta = \min(-v \cdot n,\ 1) \\
r_{\perp} = \tfrac{\eta}{\eta'}\,(v + \cos\theta\, n),\qquad r_{\parallel} = -\sqrt{\left|1 - |r_{\perp}|^2\right|}\; n,\qquad r = r_{\perp} + r_{\parallel}
```

**Totalreflexion und Schlick (Tag 6)**

```latex
\tfrac{\eta}{\eta'}\sin\theta > 1 \Rightarrow \text{reflektieren},\qquad \sin\theta = \sqrt{1 - \cos^2\theta} \\
R_0 = \left(\frac{1 - \eta_{\text{rel}}}{1 + \eta_{\text{rel}}}\right)^2,\qquad R = R_0 + (1 - R_0)(1 - \cos\theta)^5
```

**Kamera (Tag 7)**, θ = vertikaler Blickwinkel

```latex
h_{\text{viewport}} = 2 \tan(\theta / 2) \cdot d_{\text{fokus}} \\
w = \frac{\text{lookFrom} - \text{lookAt}}{|\text{lookFrom} - \text{lookAt}|},\qquad u = \frac{v_{\text{up}} \times w}{|v_{\text{up}} \times w|},\qquad v = w \times u
```

**Drehen um die Hochachse (Bonus-Tag 7)**, φ = Drehwinkel, d = Abstand LookFrom → LookAt

```latex
\vec{f} = \frac{\text{lookAt} - \text{lookFrom}}{|\text{lookAt} - \text{lookFrom}|},\qquad \vec{f}' = R_{v_{\text{up}}}(\varphi)\,\vec{f},\qquad \text{lookAt}' = \text{lookFrom} + d\,\vec{f}'
```

**Progressives Rendern (Bonus-Tag 7)**, N = Anzahl der Durchgänge, je 1 Sample

```latex
\text{Pixel} = \frac{1}{N} \sum_{k=1}^{N} \text{Farbe}_k
```

**Ressourcen**

- [Ray Tracing in One Weekend](https://raytracing.github.io/books/RayTracingInOneWeekend.html): der Leitfaden, kostenlos online
- [System.Numerics.Vector3](https://learn.microsoft.com/en-us/dotnet/api/system.numerics.vector3): Doku zu `Dot`, `Cross`, `Normalize`, `Reflect`
- [Parallel.For](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.for): Doku für Tag 8
- [ImageSharp](https://docs.sixlabors.com/articles/imagesharp/): PNG-Ausgabe
- [Raylib-cs](https://github.com/raylib-cs/raylib-cs): Fenster und Tasten für den Bonus-Tag 7, Beispiele unter [raylib.com/examples](https://www.raylib.com/examples.html)

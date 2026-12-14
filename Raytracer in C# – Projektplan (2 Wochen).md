# Raytracer in C# – Projektplan (2 Wochen)

Dec 7, 2026 · @Max Augustin

## Ziel und Rahmen

In 10 Arbeitstagen entsteht ein Raytracer in C#, der eine Szene mit matten, metallischen und gläsernen Kugeln als PNG rendert. Tag 10 ist für die Präsentation reserviert.

- **Mindestziel (bis Tag 5):** mehrere Kugeln, Antialiasing, matte und metallische Oberflächen, PNG-Ausgabe
- **Wunschziel (bis Tag 9):** Glas, frei positionierbare Kamera mit Tiefenunschärfe, Multithreading, Szene aus JSON
- **Bonus, nur bei Zeit:** Ebenen, Kommandozeilen-Parameter, Fortschrittsanzeige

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
- [ ] `Metal` mit `Vector3.Reflect` und einem Fuzz-Wert für unscharfe Spiegelung
- [ ] Szene: drei Kugeln (matt, Metall, unscharfes Metall) auf farbigem Boden
- [ ] README mit erstem Bild, Zwischenstand committen
- [ ] Rest des Tages: Rückstand aus Tag 1–4 aufholen

**Bild des Tages:** `tag05_metall.png`. **Meilenstein: Mindestziel erreicht.** Läuft es hier deutlich hinterher, gilt ab sofort die Kürzungsliste unter *Stolperfallen*.

## Woche 2: Glas, Kamera, Performance, Abschluss

In Woche 2 kommen Glas, eine echte Kamera und Multithreading dazu. Ab Tag 9 kommen keine neuen Features mehr dazu.

### Tag 6 – Glas

- [ ] `Dielectric` mit Brechungsindex (Glas: 1.5)
- [ ] Eigene `Refract`-Funktion nach Snellius schreiben (`System.Numerics` hat keine)
- [ ] Totalreflexion: Ist `ratio * sinθ > 1`, wird reflektiert statt gebrochen
- [ ] Schlick-Näherung: mit Wahrscheinlichkeit R reflektieren, sonst brechen
- [ ] Luftblase in Glas: innere Kugel mit Brechungsindex 1/1.5

**Bild des Tages:** `tag06_glas.png`, Glas, Metall und matt nebeneinander.

**Kein Bug:** Eine volle Glaskugel zeigt die Szene auf dem Kopf. Das ist physikalisch korrekt.

### Tag 7 – Kamera

- [ ] Vertikaler Blickwinkel (FOV) über `tan(θ/2)`
- [ ] `lookFrom`, `lookAt`, `vUp` → Kamera-Basis u, v, w über das Kreuzprodukt
- [ ] Tiefenunschärfe: Strahlen starten zufällig in einer Linsenscheibe (`defocusAngle`, `focusDist`)

**Bild des Tages:** `tag07_kamera.png`, dieselbe Szene schräg von oben, vordere Kugel unscharf.

### Tag 8 – Performance und Szenen

- [ ] Renderzeit mit `Stopwatch` messen (1 Thread) als Ausgangswert
- [ ] `Parallel.For` über die Bildzeilen, jede Zeile schreibt in ihren eigenen Bereich eines `Vector3[]`-Puffers
- [ ] `Random.Shared` statt `new Random()` (thread-sicher)
- [ ] Mit allen Kernen messen, Ergebnisse in die Messtabelle unten eintragen
- [ ] Fortschrittsanzeige über `Interlocked.Increment` (fertige Zeilen zählen)
- [ ] `SceneLoader`: JSON → Kugeln, Materialien, Kamera
- [ ] Abends: Finalrender starten (siehe Tag 9)

| Auflösung | Samples | Tiefe | 1 Thread | Alle Kerne | Faktor |
| --- | --- | --- | --- | --- | --- |
| 400 × 225 | 10 | 10 |  |  |  |
| 1280 × 720 | 50 | 50 |  |  |  |

**Prüfen:** Das Bild mit mehreren Threads muss aussehen wie mit einem (abgesehen vom Rauschen).

### Tag 9 – Finale Szene und Aufräumen

- [ ] Finale Szene als JSON: viele kleine zufällige Kugeln und drei große (matt, Glas, Metall), wie auf dem Titelbild des Buchs
- [ ] Erst klein testen, dann groß rendern (1920 × 1080, 100–500 Samples). Das kann Stunden dauern, deshalb schon am Abend von Tag 8 starten.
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

**Ressourcen**

- [Ray Tracing in One Weekend](https://raytracing.github.io/books/RayTracingInOneWeekend.html): der Leitfaden, kostenlos online
- [System.Numerics.Vector3](https://learn.microsoft.com/en-us/dotnet/api/system.numerics.vector3): Doku zu `Dot`, `Cross`, `Normalize`, `Reflect`
- [Parallel.For](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.parallel.for): Doku für Tag 8
- [ImageSharp](https://docs.sixlabors.com/articles/imagesharp/): PNG-Ausgabe

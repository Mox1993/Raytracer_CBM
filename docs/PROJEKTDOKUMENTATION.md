# Projektdokumentation: Raytracer in C#

Diese Dokumentation fasst zusammen, was in den neun Arbeitstagen des Projekts entstanden ist, woran es gehakt hat und wie es gelöst wurde. Grundlage sind der ursprüngliche Projektplan, das Tagesprotokoll und die Git-Historie.

![Finale Szene](../Raytracer/renders/tag08_final.png)

## Inhalt

1. [Ziel und Ergebnis](#1-ziel-und-ergebnis)
2. [Zeitlicher Ablauf](#2-zeitlicher-ablauf)
3. [Die Tage im Einzelnen](#3-die-tage-im-einzelnen)
4. [Erweiterungen über den Plan hinaus](#4-erweiterungen-über-den-plan-hinaus)
5. [Plan und Umsetzung im Vergleich](#5-plan-und-umsetzung-im-vergleich)
6. [Architektur und Designentscheidungen](#6-architektur-und-designentscheidungen)
7. [Performance](#7-performance)
8. [Fazit](#8-fazit)
9. [Anhang: Formeln](#anhang-formeln)
10. [Anhang: Typische Fehlerbilder](#anhang-typische-fehlerbilder)

## 1. Ziel und Ergebnis

Ziel war ein Raytracer in C#, der eine Szene mit matten, metallischen und gläsernen Kugeln als PNG rendert. Leitfaden war *Ray Tracing in One Weekend* von Peter Shirley. Der Plan sah zwei Stufen vor:

| Stufe | Inhalt | Erreicht |
| --- | --- | --- |
| Mindestziel (bis Tag 5) | Mehrere Kugeln, Antialiasing, matte und metallische Oberflächen, PNG-Ausgabe | ✅ Tag 5 |
| Wunschziel (bis Tag 9) | Glas, frei positionierbare Kamera mit Tiefenunschärfe, Multithreading, Szene aus JSON | ✅ vollständig |
| Bonus | Ebenen, Kommandozeilen-Parameter, Live-Vorschau mit Pfeiltasten | ✅ Ebenen, Parameter, Live-Vorschau |

Darüber hinaus kamen Lichtquellen, ein Schachbrett-Material, zehn eigene Szenen und zwei Animationen dazu (siehe [Abschnitt 4](#4-erweiterungen-über-den-plan-hinaus)).

**Technik:** .NET 10, `System.Numerics.Vector3` für Vektoren und Farben, SixLabors.ImageSharp 3.1 für PNG, Raylib-cs 8.1 für das Vorschaufenster, `System.Text.Json` für Szenen.

## 2. Zeitlicher Ablauf

Bis Tag 5 lief das Projekt genau nach Plan, ein Plantag entsprach einem Arbeitstag. Danach verschob sich die Zuordnung: Glas und Kamera gingen schneller als geplant, dafür kam die Live-Vorschau als Bonus-Tag dazu, und die Szenen aus JSON wurden mit den Lichtquellen zusammen gebaut. Die Tabelle ordnet deshalb nach Plantag und nennt das tatsächliche Datum laut Git-Historie.

| Plantag | Thema | Datum | Bild des Tages |
| --- | --- | --- | --- |
| Tag 1 | Setup, PPM/PNG, Strahl, Himmel | Mo 07.12. | `tag01_himmel.png` |
| Tag 2 | Kamera und erste Kugel | Di 08.12. | `tag02_normalen.png` |
| Tag 3 | Mehrere Objekte, Antialiasing | Mi 09.12. | `tag03_b_antialiasing.png` |
| Tag 4 | Matte Oberflächen | Do 10.12. | `tag04_c_acne_fix_gamma2_fix.png` |
| Tag 5 | Materialien, **Meilenstein** | Fr 11.12. bis Mo 14.12. | `tag05_metall.png` |
| Tag 6 | Glas | Mo 14.12. | `tag06_glas.png` |
| Tag 7 | Kamera | Di 15.12. | `tag07_b_unschaerfe.png` |
| Bonus-Tag 7 | Live-Vorschau mit Tastatur | Di 15.12. | Live-Fenster |
| Tag 8 | Multithreading und Messung | Mi 16.12. | Messtabelle |
| Tag 9 | Szenen aus JSON, Lichtquellen, finale Szene | Mi 16.12. | `tag08_final.png` |
| Zusatz | Zehn Szenen, Animationen | Do 17.12. | `renders/Ideen/` |

## 3. Die Tage im Einzelnen

### Tag 1: Setup und erstes Bild

**Gebaut:** Konsolenprojekt mit Git, erst eine PPM-Ausgabe im Textformat, dann PNG über ImageSharp. Dazu `Ray` als `readonly struct` mit `At(t) = Origin + t · Direction` und ein Himmel, der abhängig von der y-Richtung des Strahls von Weiß nach Hellblau verläuft.

**Hürden:** Die Richtungsvektoren liegen im Bereich [−1, 1], für die lineare Interpolation braucht man aber [0, 1]. Das größere Problem war die Bildorientierung: In 2D-Bildformaten wächst y nach unten, in der 3D-Szene nach oben. Ohne Spiegelung stand der Himmel auf dem Kopf.

![Tag 1](../Raytracer/renders/tag01_himmel.png)

### Tag 2: Kamera und erste Kugel

**Gebaut:** Eine einfache Kamera mit 16:9-Viewport, die für jedes Pixel einen Strahl erzeugt. Der Schnitt Strahl–Kugel läuft über die quadratische Gleichung. Treffer wurden erst rot gefärbt, dann wurde die Normale als Farbe ausgegeben.

**Hürden:** Die Mathematik dahinter zu verstehen, vor allem die Mitternachtsformel auf den Strahl anzuwenden. Relevant ist nur die erste Nullstelle, also die Vorderseite der Kugel. Die h-Variante (h = D · oc, das halbe b) kürzt die 4 heraus. Ein Zahlenbeispiel aus der Bildmitte mit a = 1, h = 1, c = 0,75: Die lange Form ergibt b² − 4ac = 4 − 3 = 1, die h-Form h² − ac = 1 − 0,75 = 0,25. Für Treffer oder kein Treffer zählt nur das Vorzeichen. Dazu kam eine Auffrischung zum Skalarprodukt.

![Tag 2](../Raytracer/renders/tag02_normalen.png)

### Tag 3: Mehrere Objekte und Antialiasing

**Gebaut:** Das Interface `IHittable`, dazu `HitRecord`, `Interval`, `Sphere` und `HittableList`, in der der nächste Treffer gewinnt. Der Render-Code wanderte in die Klasse `Camera`. Antialiasing schickt mehrere Strahlen mit zufälligem Versatz pro Pixel und mittelt die Farben.

**Hürden:** Die Normale (P − C) / r zeigt immer nach außen. Ab Glas fliegen Strahlen aber auch in der Kugel und treffen die Wand von innen. Deshalb merkt sich `FrontFace`, ob der Strahl von außen kam, und die Normale wird immer gegen den Strahl gedreht. Das Vorzeichen von `Dot(D, n)` verrät die Richtung: negativ heißt von außen, positiv heißt von innen.

![Tag 3](../Raytracer/renders/tag03_b_antialiasing.png)

### Tag 4: Matte Oberflächen

**Gebaut:** Ein Zufallsvektor auf der Einheitskugel, diffuse Streuung nach Lambert (Normale + Zufallsvektor), Rekursion mit `MaxDepth`, die Korrektur gegen Shadow Acne (t erst ab 0,001) und die Gammakorrektur.

**Hürden:** Der Zufallsvektor. Das Verfahren: drei Zahlen zwischen −1 und 1 würfeln, Punkte außerhalb der Kugel (x² + y² + z² > 1) und fast im Mittelpunkt verwerfen, dann auf Länge 1 bringen. Lambert, Rekursion, Shadow Acne und Gamma waren danach Kleinigkeiten.

| Ohne Korrekturen | Acne behoben, ohne Gamma | Mit Gamma |
| --- | --- | --- |
| ![](../Raytracer/renders/tag04_a_ohne_fixes.png) | ![](../Raytracer/renders/tag04_b_acne_fix_ohne_gamma.png) | ![](../Raytracer/renders/tag04_c_acne_fix_gamma2_fix.png) |

### Tag 5: Materialien und Meilenstein

**Gebaut:** Das zweite Interface `IMaterial` trennt Geometrie und Material. Dazu `Lambertian` mit Albedo und `Metal` mit `Vector3.Reflect` und einem Fuzz-Wert für unscharfe Spiegelung. Die README bekam das erste Bild.

**Hürden:** Kaum welche. Überraschend war, wie wenig sich `RayColor` ändern musste. Die Farbe entsteht jetzt durch kanalweise Multiplikation mit der Albedo.

**Meilenstein:** Mit diesem Tag war das Mindestziel erreicht.

![Tag 5](../Raytracer/renders/tag05_metall.png)

### Tag 6: Glas

**Gebaut:** `Dielectric` mit Brechungsindex, eine eigene `Refract`-Funktion nach Snellius (`System.Numerics` hat keine), Totalreflexion, die Schlick-Näherung und eine hohle Glaskugel aus zwei Kugeln (außen 1,5, innen 1/1,5).

**Hürden:** Das Brechungsverhältnis hängt davon ab, ob der Strahl hinein- oder hinausgeht, hier zahlte sich `FrontFace` von Tag 3 aus. Eine volle Glaskugel zeigt die Szene auf dem Kopf. Das ist kein Bug, sondern physikalisch korrekt.

| Nur Brechung | Totalreflexion | Schlick | Hohle Glaskugel |
| --- | --- | --- | --- |
| ![](../Raytracer/renders/tag06_a_brechung.png) | ![](../Raytracer/renders/tag06_b_totalreflexion.png) | ![](../Raytracer/renders/tag06_c_schlick.png) | ![](../Raytracer/renders/tag06_glas.png) |

### Tag 7: Kamera

**Gebaut:** Vertikaler Blickwinkel (`Vfov`) über tan(θ/2) statt fester Viewport-Höhe, frei positionierbare Kamera mit `LookFrom`, `LookAt` und `VUp` (Basis u, v, w über das Kreuzprodukt) und Tiefenunschärfe über eine Linsenscheibe (`DefocusAngle`, `FocusDist`).

| Vfov 90° | Vfov 40° | Schräg von oben | Tiefenunschärfe |
| --- | --- | --- | --- |
| ![](../Raytracer/renders/tag07_VFov90.png) | ![](../Raytracer/renders/tag07_VFov40.png) | ![](../Raytracer/renders/tag07_VFov_schräg.png) | ![](../Raytracer/renders/tag07_b_unschaerfe.png) |

### Bonus-Tag 7: Live-Vorschau

**Gebaut:** Ein Fenster mit Raylib-cs, in dem die Szene progressiv entsteht. Nach jeder Bewegung erscheint sofort ein grobes Bild mit einem Sample pro Pixel, das mit jedem Durchgang schärfer wird. Dafür bekam `Camera` die Methode `RenderPass`, die per `Parallel.For` in einen Puffer aufaddiert. Gesteuert wird wie eine Flugkamera: WASD bewegt, die Pfeiltasten drehen und neigen. Dazu kamen eine FPS-Anzeige, ein Randomizer für die Farben (Taste R) und später Tasten für Lampenhelligkeit und Blickwinkel.

**Hürden:** Raylib-cs und ImageSharp haben beide `Color` und `Image`, deshalb bindet jede Datei nur eine der beiden Bibliotheken ein. Nach jeder Bewegung muss der Puffer geleert werden, sonst verschmiert das alte Bild mit dem neuen. Schaut die Kamera genau senkrecht, wird das Kreuzprodukt mit `VUp` null und das Bild schwarz.

### Tag 8: Multithreading und Messung

**Gebaut:** `Parallel.For` über die Bildzeilen auch in `Render`. Jede Zeile schreibt in ihren eigenen Pufferbereich, deshalb braucht es kein `lock`. `Random.Shared` war schon thread-sicher im Einsatz. Die Renderzeiten wurden mit `Stopwatch` für 1 Thread und alle Kerne gemessen (siehe [Abschnitt 7](#7-performance)).

### Tag 9: Szenen aus JSON und finale Szene

**Gebaut:** Ein `SceneLoader` liest Kamera, Materialien und Objekte aus JSON. Materialien stehen als benanntes Verzeichnis in der Datei, Objekte verweisen per Name darauf, Vektoren werden als `[x, y, z]` geschrieben, Kommentare sind erlaubt. Ein `FinalSceneGenerator` erzeugt mit festem Zufalls-Seed die Szene vom Titelbild des Buchs (viele kleine Kugeln, drei große). Dazu kamen Kommandozeilen-Parameter für Szene, Ausgabedatei, Live-Modus und Messung.

![Finale Szene](../Raytracer/renders/tag08_final.png)

## 4. Erweiterungen über den Plan hinaus

- **Lichtquellen:** Das Material `DiffuseLight` leuchtet selbst. `IMaterial` bekam dafür eine Methode `Emitted`, und die Himmelshelligkeit ist einstellbar, damit Lampen im Dunkeln wirken.
- **Ebene:** `Plane` als unendliche Fläche, als zweiter Objekttyp neben der Kugel.
- **Schachbrett:** Das Material `Checker` mit zwei Farben, später mit eigener Albedo für die dunklen Felder.
- **Zehn Szenen:** Atom, Billard, DNA, Kugelpyramide, Seifenblasen, Sonnensystem, Spiegelkabinett, Synthwave, Tiefsee und Weihnachtsbaum, alle als JSON in `Raytracer/Scenes/JSON_Files/`.
- **Animationen:** Ein Python-Skript erzeugt pro Frame eine JSON-Datei, ein PowerShell-Skript rendert alle Frames, daraus entsteht ein Video. Umgesetzt für das Sonnensystem und das Spiegelkabinett.

| | | | | |
| --- | --- | --- | --- | --- |
| ![](../Raytracer/renders/Ideen/atom.png) | ![](../Raytracer/renders/Ideen/billard.png) | ![](../Raytracer/renders/Ideen/dna.png) | ![](../Raytracer/renders/Ideen/kugelpyramide.png) | ![](../Raytracer/renders/Ideen/seifenblasen.png) |
| ![](../Raytracer/renders/Ideen/sonnensystem.png) | ![](../Raytracer/renders/Ideen/spiegelkabinett.png) | ![](../Raytracer/renders/Ideen/synthwave.png) | ![](../Raytracer/renders/Ideen/tiefsee.png) | ![](../Raytracer/renders/Ideen/weihnachtsbaum.png) |

## 5. Plan und Umsetzung im Vergleich

| Plan | Umsetzung | Grund |
| --- | --- | --- |
| Ordner `Geometry/`, `Materials/`, `Rendering/` | Alle Kernklassen in `Core/` | Bei der Projektgröße übersichtlicher in einem Ordner |
| `ImageWriter` als eigene Klasse | `Camera.Render` speichert das PNG selbst | Nur ein Ausgabeformat nötig |
| Live-Vorschau nur bei Zeit | Als Bonus-Tag 7 vollständig umgesetzt | Glas und Kamera gingen schneller als geplant |
| Steuerung: Pfeile gehen und drehen | WASD bewegt, Pfeile drehen und neigen | Fühlt sich an wie in einem Spiel |
| `SceneLoader` an Tag 8 | An Tag 9, zusammen mit den Lichtquellen | Tag 8 blieb für Multithreading und Messung |
| Fortschrittsanzeige über `Interlocked` | Nicht umgesetzt | Erster Punkt der Kürzungsliste, die Live-Vorschau zeigt den Fortschritt ohnehin |
| Ebene optional | Umgesetzt | Für Boden und Spiegelwände in den Szenen gebraucht |

## 6. Architektur und Designentscheidungen

Zwei Interfaces tragen das Projekt: `IHittable` für alles, was getroffen werden kann, und `IMaterial` für alles, was Licht streut oder aussendet. Neue Objekte und Materialien kommen dazu, ohne dass sich die Render-Schleife ändert.

```csharp
public interface IHittable {
    bool Hit(in Ray ray, Interval rayT, out HitRecord rec); }

public interface IMaterial {
    bool Scatter(in Ray rayIn, in HitRecord rec, out Vector3 attenuation, out Ray scattered);
    Vector3 Emitted(in HitRecord rec) => Vector3.Zero; } // nur Lampen überschreiben das
```

- **`Ray` und `HitRecord` sind `struct`s:** Pro Bild entstehen Millionen davon. Als `class` müsste der Garbage Collector ständig aufräumen.
- **Materialien sind `class`es:** Mehrere Kugeln teilen sich dasselbe Material über eine Referenz. Das nutzt auch der Randomizer, der ein Material umfärbt und damit alle Kugeln damit.
- **Farben sind `Vector3`:** R, G und B von 0 bis 1. Farbmischung läuft mit derselben Mathematik wie Richtungen.
- **`float` statt `double`:** `Vector3` ist `float`-basiert und SIMD-beschleunigt. Die Genauigkeit reicht mit dem Abstand von 0,001.
- **`in`-Parameter:** vermeiden Kopien der Structs.

![Klassendiagramm](klassendiagramm.png)

*Klassendiagramm des Endstands: grün = Meilenstein (bis Tag 5), blau = Stretch Goal, ★ = einzelnes Mitglied kam später dazu.*

Jede Datei ist in der [Code-Dokumentation](CODE_DOKUMENTATION.md) Abschnitt für Abschnitt erklärt: was passiert, wie und warum.

## 7. Performance

Gemessen auf einem Intel Core i7-10700 (8 Kerne, 16 Threads), Release-Build, mit 5 Aufwärmläufen, PNG-Speichern inklusive. Ein Auszug aus der vollständigen Messreihe (Tiefe 50):

| Auflösung | Samples | 1 Thread | Alle Kerne | Faktor |
| --- | --- | --- | --- | --- |
| 400 × 225 | 100 | 2,07 s | 0,29 s | 7,1 |
| 854 × 480 | 100 | 9,95 s | 1,45 s | 6,9 |
| 1280 × 720 | 100 | 23,20 s | 3,40 s | 6,8 |
| 1920 × 1080 | 100 | 50,35 s | 6,97 s | 7,2 |
| 1920 × 1080 | 200 | 100,41 s | 13,79 s | 7,3 |
| 2560 × 1440 | 200 | 178,43 s | 24,73 s | 7,2 |

Multithreading bringt etwa Faktor 7. Das liegt knapp unter den 8 physischen Kernen, weil die zusätzlichen Hyperthreads beim reinen Rechnen kaum helfen. Die Zeit wächst linear mit Pixeln und Samples. Die Rekursionstiefe kostet kaum etwas, weil die meisten Strahlen nach wenigen Treffern im Himmel landen. Die vollständige Messreihe mit allen 40 Kombinationen steht in [MESSUNG.md](MESSUNG.md). Wiederholen lässt sich die Messung mit `dotnet run -c Release --project Raytracer -- --messung`.

## 8. Fazit

- **Mathematik zuerst verstehen:** Die größten Hürden waren nicht der Code, sondern die Mathematik dahinter: Mitternachtsformel, Skalarprodukt, Zufallsvektoren. Mit Zahlenbeispielen wurde sie greifbar.
- **Fehler zeigen sich als Bilder:** Fast kein Fehler warf eine Exception. Ein Himmel auf dem Kopf, schwarze Pünktchen oder ein zu dunkles Bild verraten jeweils eine bestimmte Ursache.
- **Gute Interfaces zahlen sich aus:** Materialien, Glas, Lichter und Ebenen kamen dazu, ohne dass die Render-Schleife umgebaut werden musste.
- **Plan als Leitplanke:** Bis zum Meilenstein wurde der Plan Schritt für Schritt abgearbeitet. Danach diente er als Orientierung, und der Puffer ging in Erweiterungen.

**Ausblick:** Dreiecke und Meshes, Texturen aus Bildern, eine BVH (Bounding Volume Hierarchy) für große Szenen und Bewegungsunschärfe (*Ray Tracing: The Next Week*).

## Anhang: Formeln

O ist der Startpunkt des Strahls, D seine Richtung, n die Normale mit Länge 1.

**Strahl (Tag 1)**

```math
P(t) = O + t \cdot D
```

**Schnitt Strahl–Kugel (Tag 2)**, Mittelpunkt C, Radius r. Kein Treffer, wenn die Diskriminante negativ ist.

```math
\vec{oc} = C - O,\quad a = D \cdot D,\quad h = D \cdot \vec{oc},\quad c = \vec{oc} \cdot \vec{oc} - r^2
```

```math
\Delta = h^2 - a c,\qquad t = \frac{h - \sqrt{\Delta}}{a}\quad\left(\text{sonst } \tfrac{h + \sqrt{\Delta}}{a}\right)
```

**Normale der Kugel (Tag 2)**

```math
n = \frac{P - C}{r}
```

**Gammakorrektur (Tag 4)**

```math
c_{\text{aus}} = \sqrt{c_{\text{linear}}}
```

**Reflexion (Tag 5)**, entspricht `Vector3.Reflect(v, n)`

```math
r = v - 2\,(v \cdot n)\, n
```

**Brechung (Tag 6)**, η/η' ist das Verhältnis der Brechungsindizes, v normalisiert

```math
\cos\theta = \min(-v \cdot n,\ 1),\qquad r_{\perp} = \tfrac{\eta}{\eta'}\,(v + \cos\theta\, n),\qquad r_{\parallel} = -\sqrt{\left|1 - |r_{\perp}|^2\right|}\; n,\qquad r = r_{\perp} + r_{\parallel}
```

**Totalreflexion und Schlick (Tag 6)**

```math
\tfrac{\eta}{\eta'}\sin\theta > 1 \Rightarrow \text{reflektieren},\qquad \sin\theta = \sqrt{1 - \cos^2\theta}
```

```math
R_0 = \left(\frac{1 - \eta_{\text{rel}}}{1 + \eta_{\text{rel}}}\right)^2,\qquad R = R_0 + (1 - R_0)(1 - \cos\theta)^5
```

**Kamera (Tag 7)**, θ = vertikaler Blickwinkel

```math
h_{\text{viewport}} = 2 \tan(\theta / 2) \cdot d_{\text{fokus}}
```

```math
w = \frac{\text{lookFrom} - \text{lookAt}}{|\text{lookFrom} - \text{lookAt}|},\qquad u = \frac{v_{\text{up}} \times w}{|v_{\text{up}} \times w|},\qquad v = w \times u
```

**Progressives Rendern (Bonus-Tag 7)**, N = Anzahl der Durchgänge mit je einem Sample

```math
\text{Pixel} = \frac{1}{N} \sum_{k=1}^{N} \text{Farbe}_k
```

## Anhang: Typische Fehlerbilder

| Symptom | Ursache | Lösung |
| --- | --- | --- |
| Bild komplett schwarz | Farbwerte nicht auf 0–255 skaliert oder `MaxDepth` = 0 | Vor der Ausgabe × 255, Tiefe prüfen |
| Schwarze Pünktchen auf Flächen | Shadow Acne: Strahl trifft die eigene Oberfläche erneut | t-Bereich ab 0,001 |
| Bild zu dunkel | Gammakorrektur fehlt | Wurzel pro Farbkanal |
| Bild steht auf dem Kopf | Bildzeilen laufen nach unten, y-Achse nach oben | y beim Erzeugen des Strahls umdrehen |
| Glas schwarz oder falsch | Brechungsverhältnis vertauscht | `ratio = FrontFace ? 1 / η : η` |
| Einzelne weiße oder schwarze Ausreißer | NaN durch Normalisieren eines Nullvektors | Bei Lambert: Richtung ≈ 0 → Normale nehmen |
| Live-Vorschau verschmiert | Puffer nach Kamerabewegung nicht geleert | `Initialize()`, `Array.Clear(accum)`, Zähler auf 0 |
| Live-Vorschau plötzlich schwarz | Blickrichtung parallel zu `VUp` | Nicht senkrecht hoch oder runter schauen |

## Quellen

- [Ray Tracing in One Weekend](https://raytracing.github.io/books/RayTracingInOneWeekend.html), Peter Shirley
- [System.Numerics.Vector3](https://learn.microsoft.com/de-de/dotnet/api/system.numerics.vector3)
- [Parallel.For](https://learn.microsoft.com/de-de/dotnet/api/system.threading.tasks.parallel.for)
- [SixLabors.ImageSharp](https://docs.sixlabors.com/articles/imagesharp/)
- [Raylib-cs](https://github.com/raylib-cs/raylib-cs)

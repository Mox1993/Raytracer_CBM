# Code erklärt – Stand nach Tag 4

Stand: 10.12.2026, Commit `2a23554` („Gamma fixed“). Jede Datei ist in Sinnabschnitte zerlegt. Pro Abschnitt gibt es drei Fragen:

- **Was** passiert?
- **Wie** passiert es?
- **Warum** muss es so sein?

Durchgehendes Beispiel: die Kamera steht im Nullpunkt, die kleine Kugel liegt bei `(0, 0, -1)` mit Radius `0.5`, das Bild ist 400 × 225 Pixel groß.

Reihenfolge: von den kleinsten Bausteinen (Ray, Interval) zu den größten (Camera, Program).

**Neu seit Tag 3** ist mit 🆕 markiert: `Interval.Clamp`, die ganze Datei `MathUtil.cs`, `Camera.MaxDepth`, Gamma und Clamp in `Render`, `LinearToGamma` und das rekursive `RayColor`. Unveränderte Abschnitte sind gleich geblieben, nur die Hinweise auf „kommt an Tag 4“ sind angepasst.

---

## 1. `Core/Ray.cs`

### `public readonly struct Ray` mit `Origin` und `Direction`

- **Was:** Ein Strahl ist ein Startpunkt plus eine Richtung. Mehr braucht man nicht, um eine Halbgerade im Raum zu beschreiben.
- **Wie:** Zwei `Vector3`-Eigenschaften, nur mit `get`. Der Konstruktor setzt beide einmal, danach ändert sich nichts mehr.
- **Warum `struct`:** Pro Bild entstehen Millionen Strahlen (400 × 225 Pixel × 100 Samples = 9 Millionen Kamerastrahlen, mit den Abprallern seit Tag 4 noch einige Millionen mehr). Ein `struct` liegt direkt auf dem Stack, der Garbage Collector muss nichts aufräumen.
- **Warum `readonly`:** Ein Strahl soll sich nach dem Erzeugen nicht mehr ändern. `readonly` macht das vom Compiler garantiert. Außerdem kann C# dann bei `in`-Parametern auf versteckte Kopien verzichten.

### `public Vector3 At(float t)`

- **Was:** Gibt den Punkt zurück, der auf dem Strahl beim Wert `t` liegt.
- **Wie:** `Origin + t * Direction`, die Geradengleichung **P(t) = A + t·b**.
- **Warum:** Jedes Objekt rechnet zuerst ein `t` aus (wie weit entlang des Strahls). Den echten 3D-Punkt braucht man danach, z. B. für die Normale.
- **Zahlenbeispiel:** Origin `(0,0,0)`, Direction `(0,0,-1)`, `t = 0.5` → Punkt `(0, 0, -0.5)`. Das ist genau die Vorderseite der kleinen Kugel.

---

## 2. `Core/Interval.cs`

### `public readonly struct Interval` mit `Min` und `Max`

- **Was:** Ein Zahlenbereich von `Min` bis `Max`. Hier: welche `t`-Werte als Treffer gelten.
- **Wie:** Zwei `readonly`-Felder, gesetzt im Konstruktor.
- **Warum:** Vorher hatte `Hit` zwei lose Parameter `tMin` und `tMax`. Als ein Objekt ist es übersichtlicher, und man kann Hilfsmethoden dranhängen. Auch hier `struct`, weil sehr viele davon entstehen (eins pro Objekt-Test in `HittableList`).

### `public bool Surrounds(float x)`

- **Was:** Liegt `x` echt **innerhalb** des Bereichs?
- **Wie:** `Min < x && x < Max`, die Ränder zählen **nicht** mit.
- **Warum streng:** Ein Treffer genau bei `t = Min` soll nicht zählen. Seit Tag 4 ist `Min = 0.001` (siehe `RayColor`), damit ein abprallender Strahl, der auf einer Oberfläche startet, nicht sofort wieder dieselbe Oberfläche trifft („Shadow Acne“).

### `public bool Contains(float x)`

- **Was:** Liegt `x` im Bereich, Ränder **eingeschlossen**?
- **Wie:** `Min <= x && x <= Max`.
- **Warum:** Wird noch nirgends benutzt. Das ist ok, sie gehört zur vollständigen Interval-Klasse aus dem Buch.

### 🆕 `public float Clamp(float x)`

- **Was:** Drückt `x` in den Bereich `[Min, Max]`. Zu klein → `Min`, zu groß → `Max`, sonst bleibt `x`.
- **Wie:** Leitet an `Math.Clamp(x, Min, Max)` weiter.
- **Warum:** Wird in `Camera.Render` mit `Interval(0, 1)` benutzt. Ein Farbwert über 1 würde mal `255.999` über 255 landen und beim Umwandeln in ein `byte` „überlaufen“ (aus 256 wird 0, aus hell wird schwarz).
- **Zahlenbeispiel:** `new Interval(0f, 1f).Clamp(1.2f)` → `1.0`. `Clamp(-0.1f)` → `0.0`. `Clamp(0.7f)` → `0.7`.
- **Warum es heute eigentlich nie greift:** Mit 50 % Albedo und Himmel ≤ 1 bleibt jede Farbe ≤ 1. Ab Tag 5 (Metall mit Albedo nahe 1, später helle Lichtquellen) wird es wichtig. Es ist ein Sicherheitsnetz.

---

## 3. `Core/HitRecord.cs`

### `public struct HitRecord` mit `T`, `P`, `Normal`, `FrontFace`

- **Was:** Der „Zettel“, auf den ein Objekt bei einem Treffer alles Wichtige schreibt.
  - `T`: wie weit entlang des Strahls
  - `P`: der Trefferpunkt im Raum (`ray.At(T)`)
  - `Normal`: die Flächennormale am Trefferpunkt, Länge 1
  - `FrontFace`: kam der Strahl von außen?
- **Wie:** Öffentliche Felder, kein `readonly`, weil das Objekt den Zettel Schritt für Schritt ausfüllt.
- **Warum ein eigener Typ:** Die Kamera soll nicht wissen, ob sie eine Kugel oder später eine Ebene getroffen hat. Sie liest nur den Zettel. **Morgen (Tag 5)** kommt `Material` dazu: dann steht auf dem Zettel auch, *wie* die Oberfläche das Licht zurückwirft.
- **Warum `struct`:** Wie beim Ray, es entstehen sehr viele davon.

### `public void SetFaceNormal(in Ray ray, Vector3 outwardNormal)`

- **Was:** Legt fest, ob der Strahl von außen oder innen kam, und dreht die Normale so, dass sie **immer gegen den Strahl** zeigt.
- **Wie:**
  1. `Vector3.Dot(ray.Direction, outwardNormal) < 0` → `FrontFace = true`.
  2. Von außen: Normale bleibt `outwardNormal`. Von innen: Normale wird umgedreht (`-outwardNormal`).
- **Warum das Skalarprodukt:** Das Skalarprodukt ist negativ, wenn zwei Vektoren in entgegengesetzte Richtungen zeigen. Strahl kommt von außen → er fliegt **gegen** die nach außen zeigende Normale → Dot < 0.
- **Zahlenbeispiel:** Strahl `(0,0,-1)`, äußere Normale vorne an der Kugel `(0,0,1)`. Dot = 0·0 + 0·0 + (−1)·1 = **−1** < 0 → von außen.
- **Warum man das braucht:** Bisher fällt es kaum auf. An Tag 6 (Glas) fliegt der Strahl durch die Kugel hindurch und trifft sie **von innen**. Dann muss man wissen, ob er gerade ins Glas hinein- oder herausgeht, sonst bricht das Licht falsch.
- **Warum `in Ray`:** Der Strahl wird nur gelesen. `in` übergibt ihn per Referenz ohne Kopie und verbietet Änderungen.

---

## 4. `Core/IHittable.cs`

### `public interface IHittable` mit `bool Hit(in Ray ray, Interval rayT, out HitRecord rec)`

- **Was:** Ein Vertrag: „Alles, was ein Strahl treffen kann, hat eine `Hit`-Methode.“
- **Wie:** Nur die Signatur, kein Code.
  - Rückgabe `bool`: Treffer ja/nein.
  - `in Ray`: Strahl wird nur gelesen.
  - `Interval rayT`: nur Treffer mit `rayT.Min < t < rayT.Max` zählen.
  - `out HitRecord rec`: bei einem Treffer wird der Zettel zurückgegeben.
- **Warum ein Interface:** Kamera und `HittableList` arbeiten nur mit `IHittable`. Ob dahinter eine `Sphere`, eine `HittableList` oder später eine `Plane` steckt, ist ihnen egal. Neue Formen kann man hinzufügen, ohne Kamera-Code zu ändern.
- **Warum `out`:** Eine Methode kann so zwei Dinge zurückgeben: das `bool` und den Zettel. Das ist das übliche C#-Muster (wie `int.TryParse`).

---

## 5. `Core/Sphere.cs`

### `public class Sphere : IHittable` mit `Center` und `Radius`

- **Was:** Eine Kugel mit Mittelpunkt und Radius, die das `IHittable`-Versprechen erfüllt.
- **Wie:** Zwei Eigenschaften nur mit `get`, gesetzt im Konstruktor.
- **Warum `class` statt `struct`:** Die Kugel wird in einer `List<IHittable>` gespeichert. Ein `struct` würde dort in eine Box gepackt (versteckte Kopie auf dem Heap). Als `class` gibt es das Objekt genau einmal, die Liste hält nur einen Verweis darauf. Außerdem gibt es nur wenige Kugeln, aber Millionen Strahlen.

### `public bool Hit(...)` – Schritt 1: Gleichung aufstellen

- **Was:** Prüft, ob der Strahl die Kugel trifft.
- **Wie:** Strahl in die Kugelgleichung einsetzen ergibt eine quadratische Gleichung in `t`. Mit der **vereinfachten Form** (`h` statt `b`):
  - `oc = Center - ray.Origin` (Vektor vom Strahlstart zum Mittelpunkt)
  - `a = D·D` (Länge der Richtung zum Quadrat)
  - `h = D·oc`
  - `c = oc·oc − r²`
  - `discriminant = h² − a·c`
- **Warum `h`:** In der normalen Mitternachtsformel ist `b = −2·h`. Die Faktoren 2 und 4 kürzen sich dann alle weg, und die Formel wird kürzer: `t = (h ± √(h² − a·c)) / a`.
- **Zahlenbeispiel** (Strahl geradeaus):
  - `oc = (0,0,-1) − (0,0,0) = (0,0,-1)`
  - `a = 1`, `h = (0,0,-1)·(0,0,-1) = 1`, `c = 1 − 0.25 = 0.75`
  - `discriminant = 1·1 − 1·0.75 = 0.25`

### Schritt 2: Kein Treffer?

- **Was:** Ist die Diskriminante negativ, gibt es keine Lösung.
- **Wie:** `if (discriminant < 0f) return false;`
- **Warum:** Die Wurzel aus einer negativen Zahl gibt es (in reellen Zahlen) nicht. Geometrisch: der Strahl fliegt an der Kugel vorbei.
- **Warum `rec = default` ganz am Anfang:** Ein `out`-Parameter **muss** vor jedem `return` einen Wert haben. Sonst meldet der Compiler einen Fehler.

### Schritt 3: Die richtige Lösung `root` wählen

- **Was:** Es gibt bis zu zwei Schnittpunkte (vorne rein, hinten raus). Gesucht ist der **nächste** im erlaubten Bereich.
- **Wie:**
  1. Zuerst die kleinere Lösung `(h − sqrtd) / a` probieren (Vorderseite).
  2. Liegt sie nicht in `rayT`, die größere `(h + sqrtd) / a` probieren (Rückseite).
  3. Liegt auch die nicht drin → `return false`.
- **Warum diese Reihenfolge:** Die kleinere Lösung ist näher an der Kamera. Man sieht immer die vorderste Fläche. Die größere braucht man nur, wenn der Strahl **in** der Kugel startet (z. B. später bei Glas) oder die vordere zu nah ist.
- **Zahlenbeispiel:** `sqrtd = 0.5` → `root = (1 − 0.5)/1 = 0.5`. Liegt in `(0, ∞)` → Treffer bei `t = 0.5`.

### Schritt 4: Zettel ausfüllen

- **Was:** `T`, `P` und die Normale in den `HitRecord` schreiben.
- **Wie:**
  - `rec.T = root`, `rec.P = ray.At(root)`
  - `outwardNormal = (rec.P − Center) / Radius`
  - `rec.SetFaceNormal(ray, outwardNormal)`
- **Warum durch `Radius` teilen:** `P − Center` zeigt vom Mittelpunkt nach außen und ist genau `Radius` lang. Durch `Radius` teilen ergibt Länge 1. Das ist billiger als `Vector3.Normalize` (keine Wurzel nötig).
- **Zahlenbeispiel:** `P = (0,0,-0.5)`, `P − Center = (0,0,0.5)`, durch 0.5 → `(0,0,1)`. Zeigt zur Kamera, Länge 1. ✔

---

## 6. `Core/HittableList.cs`

### `public class HittableList : IHittable` mit `_objects`

- **Was:** Eine Sammlung von Objekten, die sich nach außen **selbst wie ein einziges Objekt** verhält.
- **Wie:** Eine private `List<IHittable>`. `readonly` heißt hier: die Liste selbst wird nie ausgetauscht, ihr Inhalt darf sich ändern.
- **Warum `IHittable` implementieren:** Die Kamera bekommt nur „die Welt“ als `IHittable`. Sie muss nicht wissen, dass dahinter eine Liste steckt. Man könnte sogar Listen in Listen packen.
- **Warum privat:** Niemand von außen soll die Liste direkt verändern. Es gibt genau einen Weg rein: `Add`.

### `public void Add(IHittable obj)`

- **Was:** Fügt ein Objekt zur Welt hinzu.
- **Wie:** Leitet einfach an `List.Add` weiter (Expression-Body `=>`).
- **Warum:** Kleine, klare Schnittstelle nach außen.

### `public bool Hit(...)` – der nächste Treffer gewinnt

- **Was:** Fragt alle Objekte und gibt den Treffer zurück, der **am nächsten** an der Kamera liegt.
- **Wie:**
  1. `closestSoFar` startet bei `rayT.Max` (heute: unendlich).
  2. Jedes Objekt wird mit dem Bereich `(rayT.Min, closestSoFar)` gefragt.
  3. Trifft es, wird `closestSoFar = temp.T` und der Zettel übernommen.
  4. Am Ende: `hitAnything` sagt, ob überhaupt etwas getroffen wurde.
- **Warum das Limit schrumpft:** Jedes weitere Objekt darf nur noch gewinnen, wenn es **näher** ist als der bisher beste Treffer. So braucht man kein extra „vergleichen und sortieren“.
- **Zahlenbeispiel:** Ein Strahl trifft zuerst die kleine Kugel bei `t = 0.5` → `closestSoFar = 0.5`. Würde der Boden diesen Strahl bei `t = 1.2` treffen, liegt das nicht in `(0, 0.5)` → Boden wird ignoriert, er liegt ja dahinter. Die Reihenfolge in der Liste ist egal.
- **Warum `temp` und nicht direkt `rec`:** Ein Objekt, das **nicht** trifft, schreibt trotzdem `default` in seinen `out`-Parameter. Würde man direkt `rec` übergeben, wäre ein guter Treffer danach überschrieben.

---

## 🆕 7. `Core/MathUtil.cs`

### `public static class MathUtil`

- **Was:** Eine Sammlung von Mathe-Helfern, die zu keinem bestimmten Objekt gehören.
- **Wie:** `static class`, man kann keine Instanz davon anlegen. Aufruf direkt über den Klassennamen: `MathUtil.RandomUnitVector()`.
- **Warum:** Zufallsrichtungen braucht später nicht nur die Kamera, sondern auch `Lambertian` (Tag 5) und `Metal` (Fuzz). Ein gemeinsamer Ort verhindert, dass derselbe Code dreimal kopiert wird. An Tag 6 kommt `Refract` dazu, an Tag 7 `RandomInUnitDisk`.

### `private static float RandomMinusOneToOne()`

- **Was:** Eine Zufallszahl zwischen −1 und +1.
- **Wie:** `NextSingle()` liefert `0 … 1`. Mal 2 ergibt `0 … 2`, minus 1 ergibt `−1 … 1`.
- **Warum `private`:** Wird nur innerhalb von `MathUtil` gebraucht. Nach außen soll man nur fertige Richtungen bekommen.
- **Zahlenbeispiel:** `NextSingle() = 0.8` → `0.8 · 2 − 1 = 0.6`. `NextSingle() = 0.1` → `−0.8`.

### `public static Vector3 RandomUnitVector()` – Würfeln mit Verwerfen

- **Was:** Eine zufällige Richtung mit Länge 1. Alle Richtungen sind **gleich wahrscheinlich**.
- **Wie:**
  1. Einen zufälligen Punkt `p` im Würfel von −1 bis +1 würfeln (drei Zufallszahlen).
  2. `lenSq = p.LengthSquared()` (Abstand zur Mitte zum Quadrat).
  3. Liegt der Punkt **außerhalb** der Einheitskugel (`lenSq > 1`): wegwerfen, nochmal würfeln (`while (true)`).
  4. Liegt er drin: durch seine Länge teilen → Länge 1, zeigt aber noch in dieselbe Richtung.
- **Warum nicht einfach den Würfel-Punkt normalisieren:** Im Würfel gibt es in Richtung der Ecken mehr „Platz“ als in Richtung der Flächen. Richtungen zu den 8 Ecken kämen dann häufiger vor. Wenn man nur Punkte **in der Kugel** behält, ist der Platz in jede Richtung gleich groß.
- **Warum `LengthSquared` statt `Length`:** Ob `lenSq ≤ 1` oder `Länge ≤ 1`, ist dasselbe (1² = 1). Man spart sich aber die Wurzel für alle Punkte, die sowieso weggeworfen werden.
- **Warum `lenSq > 1e-30f`:** Ein Punkt ganz nah an der Mitte hat fast Länge 0. Teilen durch fast 0 ergibt riesige oder unendliche Zahlen (`NaN` im Bild = schwarze Pixel). Das Buch nimmt `1e-160`, das gibt es bei `float` nicht (kleinster normaler `float` ≈ `1e-38`). Darum `1e-30f`.
- **Wie oft wird verworfen:** Die Kugel füllt etwa 52 % des Würfels. Im Schnitt braucht man also knapp 2 Versuche.
- **Zahlenbeispiel:**
  - Wurf 1: `p = (0.9, 0.8, 0.3)`, `lenSq = 0.81 + 0.64 + 0.09 = 1.54` > 1 → verwerfen.
  - Wurf 2: `p = (0.3, −0.4, 0.0)`, `lenSq = 0.25` → behalten. Länge = `√0.25 = 0.5`. Ergebnis `(0.6, −0.8, 0.0)`, Länge 1. ✔
- **Warum `while (true)` ohne Abbruch:** Die Schleife endet über das `return`. Weil jeder Versuch mit ~52 % Chance klappt, ist das praktisch immer nach wenigen Runden fertig.

---

## 8. `Core/Camera.cs`

### `public class Camera` – Einstellungen und berechnete Felder

- **Was:** Die Kamera erzeugt für jedes Pixel Strahlen, fragt die Welt und schreibt das Bild.
- **Wie:** Zwei Gruppen von Daten:
  - **Einstellungen** (öffentlich, mit `set`): `AspectRatio`, `ImageWidth`, `SamplesPerPixel`, 🆕 `MaxDepth`, jeweils mit Standardwert.
  - **Berechnet** (privat, mit `_`): `_imageHeight`, `_center`, `_pixel00Loc`, `_pixelDeltaU`, `_pixelDeltaV`.
- **Warum getrennt:** Der Nutzer stellt nur das ein, was ihn interessiert. Alles, was daraus folgt, rechnet die Kamera selbst aus. Niemand kann von außen eine unpassende Pixelhöhe setzen.
- **Warum `_center` als Feld, obwohl immer `(0,0,0)`:** Ab Tag 7 bewegt sich die Kamera (`LookFrom`). Dann muss man nur noch die Berechnung ändern, nicht jede Stelle, die `_center` benutzt.

### 🆕 `public int MaxDepth { get; set; } = 10`

- **Was:** Wie oft ein Strahl höchstens abprallen darf.
- **Wie:** Normale Einstellung mit Standard `10`. `Program.cs` setzt `50` (wie im Buch).
- **Warum man ein Limit braucht:** `RayColor` ruft sich selbst auf. Zwischen zwei Kugeln (z. B. kleine Kugel und Boden) kann ein Strahl sehr oft hin und her springen. Ohne Limit würde der Aufruf-Stapel volllaufen (`StackOverflowException`).
- **Warum 50 reicht:** Bei 50 % Albedo bleibt nach 10 Abprallern nur noch `0.5¹⁰ ≈ 0.001` vom Licht übrig. Mehr Tiefe ändert das Bild kaum, kostet aber kaum etwas, weil die meisten Strahlen schon früher in den Himmel fliegen.

### `public void Render(IHittable world, string path)`

- **Was:** Rendert das ganze Bild und speichert es als PNG.
- **Wie:**
  1. `Initialize()` aufrufen.
  2. Leeres Bild `Image<Rgb24>` anlegen.
  3. Zwei Schleifen: `j` = Zeile (oben nach unten), `i` = Spalte (links nach rechts).
  4. Pro Pixel `SamplesPerPixel` Strahlen erzeugen, Farben aufsummieren, durch die Anzahl teilen (Mittelwert).
  5. 🆕 Jeden Farbkanal mit `LinearToGamma` umrechnen, dann mit `intensity.Clamp` auf 0…1 begrenzen.
  6. Farbe von 0…1 in 0…255 umrechnen und ins Bild schreiben.
  7. Ordner anlegen, falls er fehlt, dann `SaveAsPng`.
- **Warum `Initialize()` hier und nicht im Konstruktor:** In `Program.cs` wird `new Camera { ImageWidth = 400, ... }` benutzt. Diese Werte werden **nach** dem Konstruktor gesetzt. Würde man im Konstruktor rechnen, wären es noch die Standardwerte.
- **Warum mitteln (Antialiasing):** Ein Pixel an einer Kugelkante ist teils Kugel, teils Himmel. Mit einem Strahl wird es entweder ganz Kugel oder ganz Himmel → Treppenstufen. Mit 100 Strahlen und z. B. 30 Treffern wird es eine Mischung aus 30 % Kugel und 70 % Himmel → glatte Kante.
- **Warum `255.999` statt `255` oder `256`:** Mit `256` würde aus der Farbe `1.0` der Wert `256`, und der passt nicht in ein `byte` (0…255). Mit `255` bekäme nur exakt `1.0` den Wert 255. `255.999` verteilt die Werte gleichmäßig und bleibt unter 256.
- **Warum `using var image`:** Ein ImageSharp-Bild hält viel Speicher. `using` gibt ihn am Ende der Methode automatisch frei.
- **Warum `Directory.CreateDirectory`:** `SaveAsPng` scheitert, wenn der Ordner `renders/` noch nicht existiert. Existiert er schon, macht der Aufruf nichts.
- 🆕 **Warum erst mitteln, dann Gamma:** Licht addiert sich **linear**. Die 100 Samples sind Lichtmengen, also muss man sie im linearen Raum mitteln. Gamma ist nur die letzte Übersetzung für den Bildschirm, darum ganz am Ende.
- 🆕 **Warum erst Gamma, dann Clamp:** Die Wurzel aus einer Zahl > 1 ist immer noch > 1. Der Clamp muss also nach dem Gamma kommen, damit am Ende sicher ≤ 1 rauskommt. (Umgekehrt ginge es hier auch, weil √1 = 1, aber so ist es die Reihenfolge aus dem Buch.)
- 🆕 **Warum `intensity` in der Schleife angelegt wird:** Funktioniert, ist aber pro Pixel ein neues `Interval`. Da es ein kleines `struct` ist, kostet das fast nichts. Man könnte es auch einmal vor die Schleifen ziehen oder als `static readonly`-Feld anlegen.

### 🆕 `private static float LinearToGamma(float x)`

- **Was:** Rechnet einen linearen Helligkeitswert in einen „Gamma-2“-Wert um, wie ihn Bildbetrachter erwarten.
- **Wie:** `x > 0 ? √x : 0`. Negative Werte (sollte es nicht geben) werden 0, sonst Wurzel.
- **Warum:** Bildschirme und PNG-Betrachter gehen davon aus, dass die gespeicherten Werte schon „gamma-korrigiert“ sind. Sie zeigen einen gespeicherten Wert `v` ungefähr mit Helligkeit `v²` an. Ohne Korrektur wirkt alles viel zu dunkel (siehe `tag04_diffus.png`). Mit Wurzel hebt sich das auf: `(√x)² = x`.
- **Zahlenbeispiel:** Linear `0.25` (ein Viertel Licht, z. B. zweimal abgeprallt bei 50 %) → `√0.25 = 0.5` → Pixelwert `127` statt `63`. Linear `0.5` → `0.707` → `181`.
- **Warum `MathF.Sqrt` statt `Math.Sqrt`:** `MathF` rechnet direkt mit `float`. `Math.Sqrt` würde nach `double` umwandeln und man müsste zurückcasten.

### `private void Initialize()`

- **Was:** Rechnet aus den Einstellungen die Bildhöhe und das Pixelraster im Raum aus.
- **Wie und Zahlenbeispiel** (400 Pixel breit, 16:9):
  1. `_imageHeight = 400 / 1.777 = 225` (mindestens 1).
  2. Viewport („Fenster“ vor der Kamera): Höhe fest `2`, Breite `2 · 400 / 225 = 3.556`, Abstand `focalLength = 1`.
  3. `viewportU = (3.556, 0, 0)` zeigt nach rechts, `viewportV = (0, −2, 0)` zeigt nach **unten**.
  4. Schritt pro Pixel: `_pixelDeltaU = (0.00889, 0, 0)`, `_pixelDeltaV = (0, −0.00889, 0)`.
  5. Linke obere Ecke: `(0,0,0) − (0,0,1) − (1.778,0,0) − (0,−1,0) = (−1.778, 1, −1)`.
  6. Mitte von Pixel (0,0): Ecke + halber Schritt → `(−1.773, 0.996, −1)`.
- **Warum Breite aus `ImageWidth / _imageHeight` und nicht aus `AspectRatio`:** Die Höhe wird auf eine ganze Zahl abgerundet. Das echte Verhältnis kann dann leicht von 16:9 abweichen. Nimmt man das echte Verhältnis, sind die Pixel genau quadratisch.
- **Warum `V` negativ:** Im Bild läuft `j` von oben nach unten, in der Szene zeigt `y` nach oben. Das Minus dreht das um, sonst stünde das Bild auf dem Kopf.
- **Warum halber Schritt:** Der Strahl soll durch die **Mitte** des Pixels gehen, nicht durch seine Ecke.

### `private Ray GetRay(int i, int j)`

- **Was:** Erzeugt einen Strahl durch eine **zufällige Stelle** innerhalb von Pixel `(i, j)`.
- **Wie:**
  1. Zwei Zufallszahlen `offX`, `offY` zwischen −0.5 und +0.5.
  2. `pixelSample = _pixel00Loc + (i + offX)·_pixelDeltaU + (j + offY)·_pixelDeltaV`.
  3. Strahl von der Kamera `_center` zum `pixelSample`.
- **Warum zufällig:** Mit festen Positionen würde man immer dieselben Stellen treffen und bekäme wieder Muster. Zufällig verteilte Strahlen decken das Pixel gleichmäßig ab.
- **Warum ±0.5:** Ein Pixel ist genau einen Schritt breit. Von der Mitte aus reicht es einen halben Schritt nach links und einen halben nach rechts.
- **Warum `Random.Shared`:** Ein gemeinsamer Zufallsgenerator, nicht bei jedem Aufruf ein neuer. Er ist auch thread-sicher, das braucht man an Tag 8 für `Parallel.For`.
- **Zahlenbeispiel:** Pixel `(200, 112)`, `offX = 0.2`, `offY = −0.3` → Punkt ≈ `(−1.773 + 200.2·0.00889, 0.996 − 111.7·0.00889, −1)` ≈ `(0.007, 0.003, −1)`, also fast genau die Bildmitte.

### 🆕 `private static Vector3 RayColor(in Ray ray, int depth, IHittable world)` – Schritt 1: Abbruch

- **Was:** Ist keine Tiefe mehr übrig, gibt es kein Licht.
- **Wie:** `if (depth <= 0) return Vector3.Zero;` (schwarz).
- **Warum schwarz:** Ein Strahl, der nach 50 Abprallern immer noch nicht im Himmel ist, hat praktisch kein Licht mehr übrig. Schwarz ist die ehrlichste Antwort. Das ist die **Abbruchbedingung** der Rekursion, ohne sie würde `RayColor` sich endlos selbst aufrufen.

### Schritt 2: Treffer → abprallen (diffuse Streuung nach Lambert)

- **Was:** Trifft der Strahl etwas, prallt er in eine **zufällige** Richtung ab, bevorzugt nahe der Normale.
- **Wie:**
  1. `world.Hit(ray, new Interval(0.001f, ∞), out var rec)`.
  2. Neue Richtung: `rec.Normal + MathUtil.RandomUnitVector()`.
  3. Neuer Strahl startet im Trefferpunkt: `new Ray(rec.P, direction)`.
  4. Farbe = `0.5 · RayColor(scattered, depth − 1, world)`.
- **Warum `Normal + Zufallsrichtung`:** Man stellt sich eine Kugel mit Radius 1 vor, die außen auf dem Trefferpunkt sitzt (Mittelpunkt `P + Normal`). Ein zufälliger Punkt **auf** dieser Kugel ergibt die neue Richtung. Richtungen nahe der Normale kommen dabei häufiger vor als flache Richtungen. Genau so verhält sich eine matte Oberfläche in echt (Lambert-Gesetz: Helligkeit ∝ cos θ).
- **Warum `0.001` statt `0` (Shadow Acne):** `rec.P` ist wegen Rundungsfehlern von `float` nie exakt auf der Kugel, sondern ein winziges Stück darüber oder **darunter**. Liegt er darunter, trifft der neue Strahl dieselbe Kugel sofort wieder bei `t ≈ 0.0000001`. Das Licht wird dann ein zweites Mal halbiert → dunkle Pünktchen. Mit `Min = 0.001` werden diese Fast-Null-Treffer ignoriert.
- **Warum `0.5 ·`:** Das ist die **Albedo** (Rückstrahlvermögen): die Oberfläche schluckt 50 % des Lichts und wirft 50 % zurück. Darum ist die Kugel grau. Ab Tag 5 kommt dieser Wert aus dem Material (`Lambertian.Albedo`) und darf pro Farbkanal anders sein, z. B. `(0.8, 0.3, 0.3)` für Rot.
- **Warum `depth − 1`:** Jeder Abpraller verbraucht eine Stufe. So kommt man garantiert irgendwann bei `depth = 0` an.
- **Zahlenbeispiel** (Strahl prallt zweimal ab, dann Himmel):
  - Himmel liefert z. B. `(0.75, 0.85, 1.0)`.
  - Abpraller 2: `0.5 · (0.75, 0.85, 1.0) = (0.375, 0.425, 0.5)`.
  - Abpraller 1: `0.5 · (0.375, 0.425, 0.5) = (0.19, 0.21, 0.25)`.
  - Das ist der lineare Wert, der in `Render` gemittelt und dann per Gamma aufgehellt wird.
- **Kleiner Randfall (kommt morgen):** Ist die Zufallsrichtung fast genau `−Normal`, wird `direction` fast `(0,0,0)`. Ein Strahl ohne Richtung kann später `NaN` erzeugen. Sehr selten, aber an Tag 5 fängt `Lambertian` das mit `NearZero` ab (dann einfach `Normal` als Richtung).
- **Warum noch `static`:** Die Methode braucht weiterhin nur Strahl, Tiefe und Welt, keine Kamera-Felder.

### Schritt 3: Kein Treffer → Himmel

- **Was:** Fliegt der Strahl ins Leere, liefert der Himmel das Licht.
- **Wie:** Unverändert seit Tag 1: Richtung normalisieren, `a = 0.5 · (y + 1)`, zwischen Weiß und Hellblau mischen.
- **Warum das jetzt wichtiger ist:** Der Himmel ist die **einzige Lichtquelle** in der Szene. Jede Farbe im Bild ist am Ende Himmelslicht, das ein paarmal halbiert wurde. Darum ist die Unterseite der Kugel dunkler: dort springen Strahlen oft zwischen Kugel und Boden hin und her, bevor sie den Himmel finden.

---

## 9. `Program.cs`

### Welt bauen

- **Was:** Legt die Szene an: eine kleine Kugel und eine riesige „Boden“-Kugel.
- **Wie:** `new HittableList()` und zweimal `world.Add(new Sphere(...))`.
- **Warum Boden als Kugel mit Radius 100:** Eine Ebene gibt es noch nicht. Eine sehr große Kugel sieht aus der Nähe flach aus.
- **Zahlenbeispiel:** Mittelpunkt `y = −100.5`, Radius `100` → Oberseite bei `y = −0.5`. Das ist genau die Unterkante der kleinen Kugel (`0 − 0.5`). Die kleine Kugel liegt also auf dem Boden.

### Kamera einstellen und rendern

- **Was:** Kamera anlegen, Werte setzen, Bild rendern lassen.
- **Wie:** Objekt-Initialisierer `new Camera { AspectRatio = …, ImageWidth = …, MaxDepth = 50 }`, dann `camera.Render(world, "Raytracer/renders/tag04_gamma.png")`. `SamplesPerPixel` bleibt beim Standard 100.
- 🆕 **`MaxDepth = 50`:** Überschreibt den Standard 10 aus der Kamera. Gleicher Wert wie im Buch.
- **Tipp für schnelle Tests:** Laut Projektplan beim Ausprobieren `SamplesPerPixel = 10` setzen. Das Bild rauscht dann mehr, ist aber etwa 10× schneller fertig.
- **Warum so kurz:** Seit Tag 3 macht `Program.cs` nur noch „was soll gerendert werden“. Das „wie“ steckt in `Camera`. An Tag 8 wird die Welt aus einer JSON-Datei geladen (`SceneLoader`).
- **Hinweis zum Pfad:** `"Raytracer/renders/…"` ist relativ zum Ordner, in dem das Programm **gestartet** wird. Es passt, wenn du aus dem Repo-Ordner startest (z. B. `dotnet run --project Raytracer`). Startest du aus `Raytracer/` heraus, landet das Bild in `Raytracer/Raytracer/renders/`.

---

## Wie alles zusammenspielt (ein Pixel, von oben nach unten)

1. `Program` baut die Welt und ruft `camera.Render(world, path)`.
2. `Render` ruft `Initialize` und läuft über alle Pixel.
3. Pro Pixel 100× `GetRay` → ein `Ray` mit kleinem Zufallsversatz.
4. `RayColor(ray, 50, world)` fragt `world.Hit(...)` mit Bereich `(0.001, ∞)`. Die Welt ist eine `HittableList`.
5. Die Liste fragt jede `Sphere.Hit(...)` mit schrumpfendem `closestSoFar`. Die Kugel füllt den `HitRecord`.
6. 🆕 Treffer: `MathUtil.RandomUnitVector()` + Normale ergibt eine neue Richtung. `RayColor` ruft sich mit `depth − 1` selbst auf und halbiert das Ergebnis.
7. 🆕 Das wiederholt sich, bis der Strahl in den Himmel fliegt (Himmelsfarbe) oder `depth` 0 erreicht (schwarz).
8. `Render` mittelt die 100 Farben, 🆕 zieht pro Kanal die Wurzel (Gamma), 🆕 begrenzt auf 0…1, rechnet auf 0…255 um und speichert das PNG.

## Ausblick Tag 5

- `IMaterial` mit `Scatter(...)`: Die Zeilen „neue Richtung + 0.5 ·“ aus `RayColor` ziehen ins Material um.
- `HitRecord` und `Sphere` bekommen ein Feld `Material`.
- `Lambertian` (matt, farbige Albedo) und `Metal` (`Vector3.Reflect` + `Fuzz`).
- `RayColor` fragt dann nur noch: „Material, streust du? Wenn ja, mit welcher Farbe und in welche Richtung?“

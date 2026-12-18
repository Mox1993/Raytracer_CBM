# Code Dokumentation Raytracer C#

Finaler Stand: 18.12.2026, Commit `d0ba1cd` („Projektplan Update“) auf Branch `raytracer-stretch-goals`. Das ist der vollständige Endstand mit allen Erweiterungen: 20 `.cs`-Dateien, 761 Zeilen. Jede Datei ist in Sinnabschnitte zerlegt. Pro Abschnitt gibt es drei Fragen:

- **Was** passiert?
- **Wie** passiert es?
- **Warum** muss es so sein?

## Zwei Markierungen

- **★ Stretch Goal** = kam erst **nach dem Meilenstein Tag 5** dazu (Tag 6 Glas, Tag 7 Kamera, Bonus-Tag 7 Live-Vorschau, Tag 8 Parallel, Tag 9 JSON-Szenen, Lichtquellen, Schachbrett, Ebene, Animation). Steht ★ an einer Überschrift einer ganzen Datei, ist die ganze Datei ein Stretch Goal. Steht es nur an einem Abschnitt, gehört die Datei zum Meilenstein und nur dieser Teil kam später. Alles ohne ★ ist Meilenstein (Tag 1 bis 5), also der Stand von `main` bis Commit `dcfdcf8` („README mit Bild, Start-Anleitung und Stand“). Glas (Tag 6) und die freie Kamera (Tag 7) zählen schon zu den Stretch Goals.
- **🆕** = neu oder geändert seit dem letzten Stand dieser Doku (Tag 7, Commit `83149c2`). Wer die alte Fassung kennt, kann gezielt nach 🆕 suchen.

Die Farben im [Klassendiagramm](klassendiagramm.png) passen dazu: grün = Meilenstein, blau = Stretch Goal, ★ = einzelnes Mitglied als Stretch Goal.

## Durchgehendes Beispiel

Die Szene `Raytracer/Scenes/JSON_Files/demo.json`, also die Szene von Tag 7: Schachbrett-Boden (gelb/schwarz), blaue matte Kugel bei `(0, 0, -1.2)`, links eine hohle Glaskugel bei `(-1, 0, -1)`, rechts eine raue Goldkugel bei `(1, 0, -1)`. Die Kamera steht schräg darüber bei `(-2, 2, 1)` und schaut auf `(0, 0, -1)`, mit Blickwinkel 20° und Tiefenunschärfe. Das Bild ist 400 × 225 Pixel groß. Wo ein Abschnitt die alte Kamera im Nullpunkt als Beispiel nimmt, steht das dabei.

## Reihenfolge

1. `Core/`: von den kleinsten Bausteinen (Ray, Interval) über Formen und Materialien bis zur Kamera.
2. `Scenes/`: Szenen aus JSON-Dateien laden.
3. `Preview/`: die Live-Vorschau im Fenster.
4. `Program.cs`, die Projektdatei und die Animation.
5. Am Ende: wie alles zusammenspielt.

Frühere Stände liegen weiter in `code_erklaert_tag03.md`, `code_erklaert_tag04.md` und `code_erklaert_tag06.md`.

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

### `public float Clamp(float x)`

- **Was:** Drückt `x` in den Bereich `[Min, Max]`. Zu klein → `Min`, zu groß → `Max`, sonst bleibt `x`.
- **Wie:** Leitet an `Math.Clamp(x, Min, Max)` weiter.
- **Warum:** Wird in `Camera.ToBytes` (🆕 früher direkt in `Render`) mit `Interval(0, 1)` benutzt. Ein Farbwert über 1 würde mal `255.999` über 255 landen und beim Umwandeln in ein `byte` „überlaufen“ (aus 256 wird 0, aus hell wird schwarz).
- **Zahlenbeispiel:** `new Interval(0f, 1f).Clamp(1.2f)` → `1.0`. `Clamp(-0.1f)` → `0.0`. `Clamp(0.7f)` → `0.7`.
- **Im Meilenstein ein Sicherheitsnetz:** Jede Albedo ist ≤ 1 und der Himmel liefert höchstens 1. Ein Produkt aus Zahlen ≤ 1 bleibt ≤ 1, der Clamp greift also praktisch nie.
- 🆕 ★ **Seit den Lichtquellen wirklich nötig:** Eine Lampe darf `Emit` über 1 haben (z. B. `(4, 4, 4)`), und `SkyStrength` kann größer als 1 sein. Direkt neben einer Lampe kommen Farbwerte wie `3.2` heraus. Ohne `Clamp` würde daraus ein übergelaufenes `byte` (siehe oben), mit `Clamp` einfach reines Weiß. Benutzt wird es jetzt in `Camera.ToBytes`.

---

## 3. `Core/HitRecord.cs`

### `public struct HitRecord` mit `T`, `P`, `Normal`, `FrontFace`, `Material`

- **Was:** Der „Zettel“, auf den ein Objekt bei einem Treffer alles Wichtige schreibt.
  - `T`: wie weit entlang des Strahls
  - `P`: der Trefferpunkt im Raum (`ray.At(T)`)
  - `Normal`: die Flächennormale am Trefferpunkt, Länge 1, zeigt immer gegen den Strahl
  - `FrontFace`: kam der Strahl von außen?
  - `Material`: woraus die getroffene Oberfläche ist (seit Tag 5)
- **Wie:** Öffentliche Felder, kein `readonly`, weil das Objekt den Zettel Schritt für Schritt ausfüllt.
- **Warum ein eigener Typ:** Die Kamera soll nicht wissen, ob sie eine Kugel oder 🆕 ★ eine Ebene getroffen hat. Sie liest nur den Zettel.
- **Warum `Material` auf dem Zettel:** `RayColor` muss nach einem Treffer fragen: „Was machst du mit dem Strahl?“ Gefragt wird das Material des getroffenen Objekts. Die Kamera kennt aber nur die Welt (`IHittable`), nicht das einzelne Objekt. Also schreibt das Objekt sein Material mit auf den Zettel.
- **Warum `IMaterial` und kein bestimmter Typ:** Auf dem Zettel steht nur „irgendein Material“. Ob dahinter `Lambertian`, `Metal` oder (★) `Dielectric`, `Checker`, `DiffuseLight` steckt, entscheidet C# erst beim Aufruf von `Scatter`. Das ist dasselbe Prinzip wie bei `IHittable`.
- **Achtung `null`:** `rec = default` setzt `Material` auf `null`. Vergisst ein Objekt, `rec.Material` zu setzen, gibt es in `RayColor` eine `NullReferenceException`.
- **Warum `struct`:** Wie beim Ray, es entstehen sehr viele davon. `Material` ist dabei nur ein Verweis (8 Byte), das Material selbst wird nicht kopiert.

### `public void SetFaceNormal(in Ray ray, Vector3 outwardNormal)`

- **Was:** Legt fest, ob der Strahl von außen oder innen kam, und dreht die Normale so, dass sie **immer gegen den Strahl** zeigt.
- **Wie:**
  1. `Vector3.Dot(ray.Direction, outwardNormal) < 0` → `FrontFace = true`.
  2. Von außen: Normale bleibt `outwardNormal`. Von innen: Normale wird umgedreht (`-outwardNormal`).
- **Warum das Skalarprodukt:** Das Skalarprodukt ist negativ, wenn zwei Vektoren in entgegengesetzte Richtungen zeigen. Strahl kommt von außen → er fliegt **gegen** die nach außen zeigende Normale → Dot < 0.
- **Zahlenbeispiel:** Strahl `(0,0,-1)`, äußere Normale vorne an der Kugel `(0,0,1)`. Dot = 0·0 + 0·0 + (−1)·1 = **−1** < 0 → von außen.
- ★ **Wo man das wirklich braucht:** In `Dielectric` (Tag 6). Der Strahl fliegt durch die Glaskugel hindurch und trifft sie auf der Rückseite **von innen**. `FrontFace` sagt dann, ob er gerade ins Glas hinein (`ri = 1 / 1.5`) oder hinaus geht (`ri = 1.5`). Ohne `FrontFace` würde das Licht beim Herausgehen falsch gebrochen.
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
- **Warum ein Interface:** Kamera und `HittableList` arbeiten nur mit `IHittable`. Ob dahinter eine `Sphere`, eine `HittableList` oder eine ganz andere Form steckt, ist ihnen egal. Neue Formen kann man hinzufügen, ohne Kamera-Code zu ändern. 🆕 ★ Genau so kam später `Plane` dazu: eine neue Klasse, keine Änderung an Kamera oder Liste.
- **Warum `out`:** Eine Methode kann so zwei Dinge zurückgeben: das `bool` und den Zettel. Das ist das übliche C#-Muster (wie `int.TryParse`).

---

## 5. `Core/Sphere.cs`

### `public class Sphere : IHittable` mit `Center`, `Radius`, `Material`

- **Was:** Eine Kugel mit Mittelpunkt, Radius und Material, die das `IHittable`-Versprechen erfüllt.
- **Wie:** Drei Eigenschaften nur mit `get`, gesetzt im Konstruktor `Sphere(Vector3 center, float radius, IMaterial material)`.
- **Warum `class` statt `struct`:** Die Kugel wird in einer `List<IHittable>` gespeichert. Ein `struct` würde dort in eine Box gepackt (versteckte Kopie auf dem Heap). Als `class` gibt es das Objekt genau einmal, die Liste hält nur einen Verweis darauf. Außerdem gibt es nur wenige Kugeln, aber Millionen Strahlen.
- **Warum das Material an der Kugel hängt:** Jede Kugel kann aus etwas anderem sein. Mehrere Kugeln dürfen sich aber auch **dasselbe** Material-Objekt teilen. Das Material speichert nur Werte wie Farbe oder Brechungsindex, keinen Zustand pro Treffer.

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
- **Warum diese Reihenfolge:** Die kleinere Lösung ist näher an der Kamera. Man sieht immer die vorderste Fläche. Die größere braucht man nur, wenn der Strahl **in** der Kugel startet (★ bei Glas, Tag 6) oder die vordere zu nah ist.
- **Zahlenbeispiel:** `sqrtd = 0.5` → `root = (1 − 0.5)/1 = 0.5`. Liegt in `(0, ∞)` → Treffer bei `t = 0.5`.

### Schritt 4: Zettel ausfüllen

- **Was:** `T`, `P` und die Normale in den `HitRecord` schreiben.
- **Wie:**
  - `rec.T = root`, `rec.P = ray.At(root)`
  - `outwardNormal = (rec.P − Center) / Radius`
  - `rec.SetFaceNormal(ray, outwardNormal)`
  - `rec.Material = Material`
- **Warum durch `Radius` teilen:** `P − Center` zeigt vom Mittelpunkt nach außen und ist genau `Radius` lang. Durch `Radius` teilen ergibt Länge 1. Das ist billiger als `Vector3.Normalize` (keine Wurzel nötig).
- **Zahlenbeispiel:** `P = (0,0,-0.5)`, `P − Center = (0,0,0.5)`, durch 0.5 → `(0,0,1)`. Zeigt zur Kamera, Länge 1. ✔
- **`rec.Material = Material`:** Die Kugel schreibt ihr Material auf den Zettel. Ohne diese Zeile wäre es `null` (siehe `HitRecord`).

---

## 🆕 6. `Core/Plane.cs` ★ Stretch Goal

### `public class Plane : IHittable` mit `Point`, `Normal`, `Material`

- **Was:** Eine **unendlich große, flache Ebene**. Beschrieben durch einen beliebigen Punkt auf ihr und die Normale (die Richtung, die senkrecht aus ihr herauszeigt).
- **Wie:** Drei Eigenschaften nur mit `get`, gesetzt im Konstruktor `Plane(Vector3 point, Vector3 normal, IMaterial material)`. Der Konstruktor ruft `Vector3.Normalize(normal)`.
- **Warum normalisieren im Konstruktor:** `SetFaceNormal` verlangt eine Normale mit Länge 1. In der JSON-Datei darf man aber bequem `[0, 2, 0]` schreiben. Einmal beim Erzeugen normalisieren ist billiger als bei jedem Treffer.
- **Warum es die Ebene doch gibt:** Bis Tag 7 reichte die riesige Boden-Kugel (Radius 100). Für eigene Szenen (Spiegelkabinett, Synthwave) braucht man echte Wände und einen Boden, der bis zum Horizont geht. Eine Kugel sieht dort irgendwann rund aus.
- **Warum gleiches Interface wie `Sphere`:** Kamera, `HittableList` und `SceneLoader` müssen nichts über Ebenen wissen. Es ist einfach ein weiteres `IHittable`. Genau dafür wurde das Interface an Tag 3 gebaut.

### `public bool Hit(...)` – Strahl trifft Ebene

- **Was:** Wo (bei welchem `t`) trifft der Strahl die Ebene?
- **Wie:**
  1. `denom = Dot(ray.Direction, Normal)`.
  2. Ist `|denom| < 1e-8`, fliegt der Strahl parallel zur Ebene → kein Treffer.
  3. `t = Dot(Point − ray.Origin, Normal) / denom`.
  4. Liegt `t` nicht in `rayT` (`Surrounds`) → kein Treffer.
  5. Zettel ausfüllen: `T`, `P = ray.At(t)`, `SetFaceNormal(ray, Normal)`, `Material`.
- **Warum diese Formel:** Ein Punkt `X` liegt auf der Ebene, wenn `(X − Point) · Normal = 0` ist (der Weg vom Ebenenpunkt zu `X` läuft flach in der Ebene, also senkrecht zur Normale). Setzt man den Strahl `X = Origin + t · Direction` ein und stellt nach `t` um, kommt genau Schritt 3 heraus.
- **Warum Schritt 2:** `denom = 0` heißt, der Strahl steht senkrecht zur Normale, er fliegt also parallel zur Ebene. Dann würde man durch 0 teilen. `1e-8` statt `== 0`, weil `float` selten genau 0 ist (wie bei `NearZero`).
- **Warum nur ein `t`:** Anders als bei der Kugel gibt es höchstens einen Schnittpunkt. Darum ist `Hit` viel kürzer.
- **Warum `SetFaceNormal`:** Die Ebene hat zwei Seiten. Von oben zeigt die Normale zum Strahl, von unten wird sie umgedreht. So funktioniert Licht auf beiden Seiten.
- **Zahlenbeispiel:** Boden `Point = (0, -0.5, 0)`, `Normal = (0, 1, 0)`. Strahl von `(0, 0, 0)` Richtung `(0, -1, -1)`:
  - `denom = −1`
  - `Point − Origin = (0, −0.5, 0)`, mal Normale = `−0.5`
  - `t = −0.5 / −1 = 0.5` → Punkt `(0, −0.5, −0.5)`. Liegt genau auf dem Boden ✔

---

## 7. `Core/HittableList.cs`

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

## 8. `Core/MathUtil.cs`

### `public static class MathUtil`

- **Was:** Eine Sammlung von Mathe-Helfern, die zu keinem bestimmten Objekt gehören.
- **Wie:** `static class`, man kann keine Instanz davon anlegen. Aufruf direkt über den Klassennamen: `MathUtil.RandomUnitVector()`.
- **Warum:** Zufallsrichtungen brauchen `Lambertian`, `Metal` (Fuzz) und ★ `Checker`, ★ Brechung braucht `Dielectric`, ★ die Linse der Kamera braucht `RandomInUnitDisk`. Ein gemeinsamer Ort verhindert, dass derselbe Code mehrfach kopiert wird.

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

### `public static Vector3 RandomInUnitDisk()` – Würfeln mit Verwerfen, nur flach ★ Tag 7

- **Was:** Ein zufälliger Punkt **in** einer Scheibe mit Radius 1 (z = 0). Wird für die Tiefenunschärfe gebraucht: Dort startet jeder Strahl an einer zufälligen Stelle auf der Linse.
- **Wie:**
  1. Einen Punkt `p = (x, y, 0)` im Quadrat von −1 bis +1 würfeln.
  2. Liegt er außerhalb des Kreises (`p.LengthSquared() >= 1`): wegwerfen, nochmal.
  3. Sonst `p` zurückgeben, **ohne** Normalisieren.
- **Warum nicht normalisieren:** Bei `RandomUnitVector` wollten wir eine Richtung (Länge 1, also ein Punkt **auf** der Kugel). Hier wollen wir eine Stelle **irgendwo auf** der Linsenscheibe, auch nahe der Mitte. Normalisieren würde alle Punkte auf den Rand schieben, dann wäre die Linse ein Ring.
- **Warum verwerfen statt einfach im Quadrat bleiben:** Eine echte Linse ist rund. Mit Punkten aus dem Quadrat wären die unscharfen Flecken im Bild eckig.
- **Warum `< 1f` und nicht `<= 1f` wie bei `RandomUnitVector`:** Beides geht. Ein Punkt genau auf dem Rand kommt praktisch nie vor. Die untere Grenze `1e-30` von `RandomUnitVector` braucht es hier nicht, weil nicht durch die Länge geteilt wird. Der Punkt `(0, 0, 0)` ist erlaubt, das ist einfach die Linsenmitte.
- **Wie oft wird verworfen:** Der Kreis füllt π/4 ≈ 78.5 % des Quadrats. Im Schnitt braucht man etwa 1.3 Versuche.
- **Zahlenbeispiel:**
  - Wurf 1: `(0.9, 0.7, 0)`, `0.81 + 0.49 = 1.30` ≥ 1 → verwerfen.
  - Wurf 2: `(0.3, −0.5, 0)`, `0.09 + 0.25 = 0.34` < 1 → `(0.3, −0.5, 0)` zurückgeben.
- **Warum `z = 0`:** Die Scheibe ist flach. Wie sie im Raum liegt (quer zur Blickrichtung), entscheidet erst die Kamera mit `_defocusDiskU` und `_defocusDiskV`.

### `public static bool NearZero(Vector3 v)`

- **Was:** Prüft, ob ein Vektor praktisch der Nullvektor ist.
- **Wie:** Alle drei Komponenten müssen betragsmäßig kleiner als `1e-8` sein (`MathF.Abs(v.X) < eps && …`).
- **Warum:** In `Lambertian` wird `Normal + RandomUnitVector()` gerechnet. Ist die Zufallsrichtung fast genau `−Normal`, kommt fast `(0, 0, 0)` heraus. Ein Strahl ohne Richtung macht später beim Normalisieren `NaN` (0 / 0), und ein einziges `NaN` macht das ganze Pixel schwarz.
- **Warum nicht `v == Vector3.Zero`:** `float` ist selten **genau** 0. Aus `0.6 + (−0.6000001)` wird `−0.0000001`, nicht 0. Darum ein kleiner Toleranzbereich.
- **Zahlenbeispiel:** `(0.00000001, 0, −0.000000005)` → alle drei < `1e-8` → `true`. `(0.001, 0, 0)` → `false`.

### `public static Vector3 Refract(Vector3 uv, Vector3 n, float ratio)` – Brechung nach Snellius ★ Tag 6

- **Was:** Berechnet die Richtung eines Strahls, nachdem er von einem Material in ein anderes übergegangen ist (z. B. Luft → Glas).
- **Voraussetzungen:** `uv` hat Länge 1, `n` hat Länge 1 und zeigt **gegen** den Strahl (dafür sorgt `SetFaceNormal`), `ratio = η / η′` („woher“ geteilt durch „wohin“).
- **Wie:** Der neue Strahl wird in zwei Teile zerlegt und jeder Teil einzeln ausgerechnet:
  1. `cosTheta = Min(Dot(−uv, n), 1)`: Kosinus des Einfallswinkels.
  2. `rOutPerp = ratio · (uv + cosTheta · n)`: der Teil **entlang der Fläche** („⊥“ = senkrecht zur Normale).
  3. `rOutParallel = −√|1 − |rOutPerp|²| · n`: der Teil **entlang der Normale** in die Fläche hinein („∥“ = parallel zur Normale).
  4. Ergebnis: `rOutPerp + rOutParallel`.
- **Warum Schritt 1:** Das Skalarprodukt zweier Vektoren der Länge 1 ist der Kosinus des Winkels zwischen ihnen. `−uv` zeigt zurück, woher der Strahl kam, also ist das genau der Winkel θ zur Normale. Das `Min(…, 1)` fängt Rundungsfehler ab: wird das Produkt `1.0000001`, wäre später `1 − cos²` negativ und die Wurzel `NaN`.
- **Warum Schritt 2:** `uv` zeigt um genau `cosTheta` in die Fläche hinein. `uv + cosTheta · n` hebt diesen Teil auf, übrig bleibt der flache Teil mit Länge `sin θ`. Snellius sagt `sin θ′ = ratio · sin θ`. Also ist der flache Teil des neuen Strahls einfach `ratio` mal so lang.
- **Warum Schritt 3:** Der neue Strahl soll wieder Länge 1 haben. Pythagoras: `|⊥|² + |∥|² = 1`, also `|∥| = √(1 − |⊥|²)`. Das Minus, weil dieser Teil in die Fläche hinein zeigt, also gegen `n`.
- **Warum `MathF.Abs` in der Wurzel:** Nur zur Sicherheit, so wie im Buch. Ist `1 − |⊥|² < 0`, gibt es keine Brechung (Totalreflexion). Das prüft aber schon `Dielectric` vorher (`cannotRefract`), darum kommt `Refract` hier nie mit einem negativen Wert an.
- **Warum selbst schreiben:** `System.Numerics` hat `Vector3.Reflect`, aber kein `Refract`.
- **Zahlenbeispiel** (Luft → Glas, 45°, in 2D):
  - `uv = (0.707, −0.707)`, `n = (0, 1)`, `ratio = 1 / 1.5 = 0.667`
  - `cosTheta = Dot((−0.707, 0.707), (0, 1)) = 0.707`
  - `uv + 0.707 · n = (0.707, 0)`, mal `0.667` → `rOutPerp = (0.471, 0)`
  - `1 − 0.471² = 0.778`, `√0.778 = 0.882` → `rOutParallel = (0, −0.882)`
  - Ergebnis `(0.471, −0.882)`, Länge 1 ✔. Winkel `asin(0.471) = 28.1°`. Probe Snellius: `1.0 · sin 45° = 0.707` und `1.5 · sin 28.1° = 0.707` ✔

---


## 9. `Core/IMaterial.cs` (🆕 ★ `Emitted`)

### `public interface IMaterial` mit `bool Scatter(in Ray rayIn, in HitRecord rec, out Vector3 attenuation, out Ray scattered)`

- **Was:** Ein Vertrag: „Ein Material entscheidet, was mit einem Strahl am Trefferpunkt passiert.“
- **Wie:** Eine Methode mit zwei Eingaben und drei Ausgaben:
  - `in Ray rayIn`: der ankommende Strahl (nur gelesen)
  - `in HitRecord rec`: der Zettel mit Trefferpunkt, Normale und `FrontFace`
  - `out Vector3 attenuation`: wie viel Licht pro Farbkanal übrig bleibt (R, G, B je 0 … 1)
  - `out Ray scattered`: der neue Strahl, der weiterfliegt
  - Rückgabe `bool`: `true` = Strahl fliegt weiter, `false` = Licht wird verschluckt
- **Warum ein Interface:** Vorher stand in `RayColor` fest „zufällig abprallen, mal 0.5“. Damit war jede Oberfläche dasselbe graue Matt. Jetzt kann jede Kugel ein anderes Verhalten haben, ohne dass `RayColor` geändert werden muss. Neue Materialien kommen einfach als neue Klasse dazu.
- **Warum zwei `out`-Parameter plus `bool`:** Eine Methode kann nur einen Rückgabewert haben. Mit `out` gibt sie drei Dinge auf einmal zurück. Das ist dasselbe Muster wie bei `IHittable.Hit`.
- **Warum `in HitRecord`:** Der Zettel ist ein `struct` mit fünf Feldern. `in` übergibt ihn ohne Kopie und verbietet Änderungen.

### 🆕 ★ `Vector3 Emitted(in HitRecord rec) => Vector3.Zero` (Default-Interface-Methode)

- **Was:** Wie viel Licht das Material **selbst** abgibt. Für fast alle Materialien: keins.
- **Wie:** Die Methode steht **mit Code** im Interface: `=> Vector3.Zero`. Klassen, die nichts tun, erben diesen Standard. Nur `DiffuseLight` schreibt eine eigene Fassung.
- **Warum im Interface mit Standard:** Sonst müssten `Lambertian`, `Metal`, `Dielectric` und `Checker` alle dieselbe Zeile `public Vector3 Emitted(...) => Vector3.Zero;` bekommen. Seit C# 8 darf ein Interface solche Standard-Methoden haben („Default Interface Methods“).
- **Warum `in HitRecord` als Parameter, obwohl `DiffuseLight` ihn nicht braucht:** So steht es im zweiten Buch. Eine Lampe mit Muster (z. B. leuchtende Streifen) könnte später am Trefferpunkt eine andere Farbe abgeben.
- **Wo es benutzt wird:** In `Camera.RayColor`: `emitted + attenuation · RayColor(…)`.

---

## 10. `Core/Lambertian.cs`

### `public class Lambertian : IMaterial` mit `Albedo`

- **Was:** Eine **matte** Oberfläche, wie Papier, Kreide oder unlackiertes Holz.
- **Wie:** Eine Eigenschaft `Albedo` vom Typ `Vector3`, gesetzt im Konstruktor. 🆕 ★ Sie hat jetzt `{ get; set; }`, damit Taste R in der Live-Vorschau die Farbe ändern kann (im Meilenstein nur `get`).
- **Warum `Vector3` als Farbe:** Albedo heißt „wie viel Licht wird zurückgeworfen“, getrennt für Rot, Grün und Blau. An Tag 4 stand dort fest `0.5f`, das ist Albedo `(0.5, 0.5, 0.5)`, also grau. Jetzt darf jeder Kanal anders sein.
- **Zahlenbeispiel:** Die blaue Kugel hat `(0.1, 0.2, 0.5)`: sie wirft 10 % Rot, 20 % Grün und 50 % Blau zurück. Der Boden `(0.8, 0.8, 0.0)` wirft gar kein Blau zurück, darum ist er gelb.

### `public bool Scatter(...)`

- **Was:** Streut den Strahl in eine zufällige Richtung, bevorzugt nahe der Normale.
- **Wie:**
  1. `direction = rec.Normal + MathUtil.RandomUnitVector()` (genau wie bisher in `RayColor`).
  2. Ist `direction` fast `(0, 0, 0)` (`NearZero`), stattdessen einfach `rec.Normal` nehmen.
  3. `scattered = new Ray(rec.P, direction)`, `attenuation = Albedo`.
  4. Immer `return true`.
- **Warum `Normal + Zufallsrichtung`:** Gleiche Idee wie an Tag 4: eine Kugel mit Radius 1 sitzt außen auf dem Trefferpunkt, ein zufälliger Punkt auf ihr ergibt die neue Richtung. Richtungen nahe der Normale kommen häufiger vor (Lambert-Gesetz).
- **Warum immer `true`:** Eine matte Fläche schluckt nie das ganze Licht auf einmal. Wie viel sie schluckt, regelt die Albedo.
- **Warum `rayIn` nicht benutzt wird:** Eine matte Fläche „vergisst“, woher das Licht kam. Die neue Richtung hängt nur von der Normale ab. Der Parameter muss trotzdem da sein, weil das Interface ihn verlangt.
- **Zahlenbeispiel:** Normale `(0, 0, 1)`, Zufall `(0.6, −0.8, 0)` → Richtung `(0.6, −0.8, 1)`. Randfall: Zufall `(0, 0, −1)` → Richtung `(0, 0, 0)` → `NearZero` → Richtung wird `(0, 0, 1)`.

---

## 11. `Core/Metal.cs`

### `public class Metal : IMaterial` mit `Albedo` und `Fuzz`

- **Was:** Eine **spiegelnde** Oberfläche, optional etwas verschwommen.
- **Wie:** `Albedo` färbt das Spiegelbild (Gold: `(0.8, 0.6, 0.2)`, 🆕 ★ mit `set` für Taste R). `Fuzz` sagt, wie unscharf: `0` = perfekter Spiegel, `1` = sehr rau. Im Konstruktor wird `Fuzz` auf höchstens 1 begrenzt (`fuzz < 1f ? fuzz : 1f`).
- **Warum höchstens 1:** Mit Fuzz größer als 1 würden sehr viele Strahlen in die Kugel hinein zeigen und verschluckt. So steht es auch im Buch.

### `public bool Scatter(...)`

- **Was:** Spiegelt den Strahl nach „Einfallswinkel = Ausfallswinkel“ und wackelt dann ein bisschen an der Richtung.
- **Wie:**
  1. `reflected = Vector3.Reflect(rayIn.Direction, rec.Normal)`. Das rechnet `r = v − 2 (v·n) n`.
  2. `reflected = Normalize(reflected) + Fuzz · RandomUnitVector()`.
  3. `scattered = new Ray(rec.P, reflected)`, `attenuation = Albedo`.
  4. `return Dot(scattered.Direction, rec.Normal) > 0`.
- **Warum `v − 2 (v·n) n`:** `(v·n) n` ist der Teil von `v`, der in die Fläche hinein zeigt. Einmal abziehen ergibt einen Strahl flach entlang der Fläche, zweimal abziehen dreht diesen Teil um, er zeigt jetzt genauso weit **heraus**. Der Teil entlang der Fläche bleibt gleich. Das ist genau „Einfallswinkel = Ausfallswinkel“.
- **Warum erst normalisieren, dann Fuzz:** Unsere Kamerastrahlen haben keine Länge 1. Ohne Normalisieren wäre `Fuzz = 0.3` bei einem langen Strahl kaum zu sehen und bei einem kurzen riesig. Mit Länge 1 bedeutet Fuzz immer dasselbe: Die Spitze landet auf einer Kugel mit Radius `Fuzz` um die perfekte Spiegelrichtung.
- **Warum `> 0` prüfen:** Durch den Fuzz-Zufall kann die Richtung **in** die Kugel zeigen. So ein Strahl kann nicht entstehen, also wird er verschluckt: `false`, und `RayColor` gibt Schwarz zurück. Darum wirkt die Goldkugel mit Fuzz 1.0 etwas dunkler.
- **Warum `attenuation` trotzdem gesetzt wird:** Ein `out`-Parameter muss in **jedem** Fall einen Wert haben, auch wenn `false` zurückkommt. Sonst meldet der Compiler einen Fehler.
- **Zahlenbeispiel** (Strahl schräg auf den Boden, 2D, Normale `(0, 1)`):
  - `v = (1, −1)`, `v·n = −1` → `r = (1, −1) − 2·(−1)·(0, 1) = (1, 1)`, normalisiert `(0.707, 0.707)`.
  - Fuzz 0.3, Zufall `(0, −1)` → `(0.707, 0.407)`. `Dot` mit `n` = 0.407 > 0 → weiter.
  - Fuzz 1.0, gleicher Zufall → `(0.707, −0.293)`. `Dot` = −0.293 → **verschluckt**.
  - Farbe: Gold `(0.8, 0.6, 0.2)` × Himmel `(0.75, 0.85, 1.0)` = `(0.6, 0.51, 0.2)`, kanalweise multipliziert.

---

## 12. `Core/Dielectric.cs` ★ Stretch Goal (Tag 6)

### `public class Dielectric : IMaterial` mit `RefractionIndex`

- **Was:** Ein **durchsichtiges** Material wie Glas oder Wasser. Der Strahl geht hinein und wird dabei gebrochen. Manchmal wird er auch gespiegelt.
- **Wie:** Eine Eigenschaft `RefractionIndex` (η, „eta“). Glas `1.5`, Wasser `1.33`, Luft `1.0`.
- **Warum es „relativ“ ist:** η ist immer im Verhältnis zur Umgebung gemeint. `1.5` heißt „Glas in Luft“. Die Luftblase im Glas bekommt darum `1 / 1.5`: Luft ist im Verhältnis zum Glas um sie herum „dünner“.

### `public bool Scatter(...)` – Schritt 1: ri und Winkel

- **Was:** Bestimmt, in welche Richtung der Übergang geht und unter welchem Winkel der Strahl auftrifft.
- **Wie:**
  1. `attenuation = Vector3.One`.
  2. `ri = rec.FrontFace ? 1f / RefractionIndex : RefractionIndex`.
  3. `unit = Vector3.Normalize(rayIn.Direction)`.
  4. `cosTheta = MathF.Min(Dot(−unit, rec.Normal), 1f)`, `sinTheta = √(1 − cos²)`.
- **Warum `attenuation = (1, 1, 1)`:** Klares Glas schluckt nichts und färbt nichts. Alles Licht kommt durch (oder wird gespiegelt).
- **Warum `ri` von `FrontFace` abhängt:** `ri` ist `η / η′`, „woher“ durch „wohin“. Von außen: Luft → Glas = `1 / 1.5 = 0.667`. Von innen: Glas → Luft = `1.5 / 1 = 1.5`.
- **Warum normalisieren:** `Refract` und der Kosinus funktionieren nur mit Länge 1. Ohne `Normalize` ist `Dot(−unit, n)` kein Kosinus, und die ganze Brechung kippt.
- **Warum `sin` aus `cos`:** `sin² + cos² = 1`, also `sin = √(1 − cos²)`. Das spart eine zweite Winkelrechnung.

### Schritt 2: Totalreflexion (`cannotRefract`)

- **Was:** Prüft, ob Brechung überhaupt möglich ist.
- **Wie:** `cannotRefract = ri * sinTheta > 1f`.
- **Warum:** Snellius sagt `sin θ′ = ri · sin θ`. Einen Sinus größer als 1 gibt es nicht. Dann gibt es keinen Winkel θ′, der Strahl kommt nicht hinaus und wird vollständig gespiegelt.
- **Wann passiert das:** Nur beim Herausgehen aus dem dichteren Material (`ri > 1`). Bei Glas → Luft ab `sin θ = 1 / 1.5 = 0.667`, also ab **41.8°** (Grenzwinkel). Von Luft in Glas (`ri = 0.667`) nie.
- **Zahlenbeispiel:** Strahl im Glas, 50° zur Normale: `1.5 · sin 50° = 1.5 · 0.766 = 1.149` > 1 → `cannotRefract = true`.

### Schritt 3: Schlick würfeln, dann spiegeln oder brechen

- **Was:** Echtes Glas spiegelt immer ein bisschen, bei flachem Blick viel. Ein Strahl kann aber nur eine Richtung nehmen. Darum wird gewürfelt.
- **Wie:**
  1. `reflect = cannotRefract || Reflectance(cosTheta, ri) > Random.Shared.NextSingle()`.
  2. `direction = reflect ? Vector3.Reflect(unit, rec.Normal) : MathUtil.Refract(unit, rec.Normal, ri)`.
  3. `scattered = new Ray(rec.P, direction)`, `return true`.
- **Warum würfeln:** `Reflectance` liefert einen Anteil R, z. B. 0.04. Mit Wahrscheinlichkeit R wird gespiegelt, sonst gebrochen. Ein einzelner Strahl macht nur eins von beiden, aber über 100 Samples pro Pixel mittelt sich das zum richtigen Anteil.
- **Warum `||` zuerst `cannotRefract`:** Ist Brechung unmöglich, muss gar nicht gewürfelt werden. `||` wertet die rechte Seite dann gar nicht erst aus.
- **Warum immer `true`:** Glas verschluckt nie. Der Strahl geht immer irgendwo weiter.
- **Der bedingte Ausdruck `? :`:** `a ? b : c` heißt „wenn a, dann b, sonst c“. Hier spart er ein `if`/`else` mit zwei Zuweisungen.

### `private static float Reflectance(float cosine, float ri)` – Schlick-Näherung

- **Was:** Wie viel Licht wird an der Fläche gespiegelt, abhängig vom Winkel?
- **Wie:** `r0 = ((1 − ri) / (1 + ri))²`, dann `R = r0 + (1 − r0) · (1 − cos)⁵`.
- **Warum diese Formel:** Die echte Formel (Fresnel) ist lang. Christophe Schlick hat 1994 gezeigt, dass diese kurze Formel fast dasselbe ergibt. `r0` ist der Anteil beim Blick genau senkrecht drauf, `(1 − cos)⁵` lässt den Anteil zum flachen Blick hin stark steigen.
- **Warum `private static`:** Wird nur in `Dielectric` gebraucht und benutzt keine Felder der Instanz.
- **Zahlenbeispiel** (Glas, `ri = 0.667`):
  - `r0 = (0.333 / 1.667)² = 0.2² = 0.04`: senkrecht drauf spiegelt Glas 4 %.
  - Bei 45°: `cos = 0.707`, `(0.293)⁵ = 0.002` → `R = 0.04 + 0.96 · 0.002 ≈ 0.042`.
  - Bei 80°: `cos = 0.174`, `(0.826)⁵ = 0.384` → `R = 0.04 + 0.96 · 0.384 ≈ 0.41`. Darum glänzt eine Glaskugel am Rand.

### Ganzer Weg durch die hohle Glaskugel (Beispiel)

Ein Strahl fliegt durch die linke Kugel und trifft vier Flächen. Jedes Mal wird `Scatter` des getroffenen Materials gefragt:

1. Außenkugel von außen: `FrontFace = true`, `ri = 1 / 1.5 = 0.667` → Luft → Glas.
2. Innenkugel von außen: `FrontFace = true`, `ri = 1 / (1/1.5) = 1.5` → Glas → Luft.
3. Innenkugel von innen: `FrontFace = false`, `ri = 1/1.5 = 0.667` → Luft → Glas.
4. Außenkugel von innen: `FrontFace = false`, `ri = 1.5` → Glas → Luft.

Darum funktioniert der Trick mit `1 / 1.5` für die innere Kugel: Sie macht aus jedem Übergang genau das Richtige, ohne dass `Dielectric` von der anderen Kugel weiß.

---

## 🆕 13. `Core/Checker.cs` ★ Stretch Goal

### `public class Checker : IMaterial` mit `Albedo`, `Albedo2`, `Feld`

- **Was:** Ein **mattes Schachbrett-Material**. Es streut wie `Lambertian`, die Farbe hängt aber davon ab, in welchem Feld der Treffer liegt.
- **Wie:**
  - `Albedo`: Farbe der hellen Felder (mit `set`, Taste R darf sie ändern).
  - `Albedo2`: Farbe der dunklen Felder. Im Konstruktor `= default`, also schwarz, wenn man nichts angibt.
  - `Feld`: Kantenlänge eines Feldes (in der JSON Standard `0.5`).
- **Warum ein Material und keine eigene Form:** Das Muster ist nur eine Farbe. Ob der Boden eine Kugel oder eine `Plane` ist, ist egal, jede Form kann ein `Checker`-Material bekommen.
- **Warum `Albedo2` dazukam:** Für die Spiegelkabinett-Animation sollten die dunklen Felder nicht ganz schwarz sein. `= default` im Konstruktor sorgt dafür, dass alte Szenen ohne `albedo2` gleich aussehen wie vorher.

### `public bool Scatter(...)`

- **Was:** Streuen wie matt, Farbe nach Feld.
- **Wie:**
  1. Richtung = `Normal + RandomUnitVector()`, bei `NearZero` die Normale (genau wie `Lambertian`).
  2. `kx = Floor(P.X / Feld)`, `kz = Floor(P.Z / Feld)`: Nummer des Feldes in x- und z-Richtung.
  3. `gerade = ((kx + kz) & 1) == 0`.
  4. `attenuation = gerade ? Albedo : Albedo2`.
- **Warum `Floor` und nicht `(int)`:** `(int)` schneidet Richtung 0 ab. Aus `−0.3` und aus `+0.3` würde beide Male `0`, das Feld um den Nullpunkt wäre doppelt so breit. `Floor` rundet immer nach unten: `−0.3` → `−1`, `0.3` → `0`.
- **Warum `kx + kz` gerade/ungerade:** Geht man ein Feld nach rechts oder nach vorne, ändert sich die Summe um 1, also wechselt gerade ↔ ungerade. Genau das ist ein Schachbrett.
- **Warum `& 1` statt `% 2`:** `& 1` schaut nur auf das letzte Bit. Bei negativen Zahlen liefert `% 2` in C# `−1` statt `1`, `& 1` liefert immer `0` oder `1`.
- **Warum nur x und z:** Das Muster liegt in der waagerechten Ebene (Boden). `Y` wird ignoriert. Auf einer senkrechten Wand gäbe es Streifen statt Karos.
- **Zahlenbeispiel** (`Feld = 0.5`): Treffer bei `P = (0.7, −0.5, −1.2)` → `kx = Floor(1.4) = 1`, `kz = Floor(−2.4) = −3`, Summe `−2`, gerade → `Albedo` (gelb).

---

## 🆕 14. `Core/DiffuseLight.cs` ★ Stretch Goal

### `public class DiffuseLight : IMaterial` mit `Emit`

- **Was:** Eine **Lampe**. Die Oberfläche leuchtet selbst und wirft kein Licht zurück.
- **Wie:** Eine Eigenschaft `Emit` (`Vector3`, mit `set`): wie viel Licht pro Kanal abgegeben wird.
- **Warum `Emit` über 1 liegen darf:** Albedo ist ein Anteil (0 … 1). Licht ist eine Menge. Eine Lampe mit `(4, 4, 4)` ist viermal so hell wie der normale Himmel. Nur so kann eine kleine Lampe einen ganzen Raum erhellen, denn nach jedem Abprallen bleibt nur ein Teil übrig.
- **Warum mit `set`:** Taste R würfelt einen neuen Farbton, `+` und `-` machen alle Lampen heller oder dunkler (siehe `Program.cs`).

### `public bool Scatter(...)` und `public Vector3 Emitted(in HitRecord rec)`

- **Was:** `Scatter` beendet den Pfad, `Emitted` liefert das Licht.
- **Wie:** `Scatter` setzt `attenuation` und `scattered` auf `default` und gibt `false` zurück. `Emitted` gibt einfach `Emit` zurück.
- **Warum `false`:** Der Strahl wird rückwärts von der Kamera verfolgt. Trifft er eine Lampe, ist klar, woher das Licht kommt. Weiterfliegen ist unnötig.
- **Warum `default` setzen:** `out`-Parameter müssen immer einen Wert haben, auch wenn sie nicht benutzt werden.
- **Zusammenspiel mit `RayColor`:** `emitted + attenuation · RayColor(…)`. Bei einer Lampe ist `Scatter` `false`, also kommt nur `emitted` zurück. Bei allen anderen Materialien ist `emitted = 0`, also ändert sich nichts gegenüber vorher.
- **Zahlenbeispiel:** Ein Strahl trifft die rote Kugel `(0.8, 0.2, 0.2)` und prallt in eine Lampe `(4, 4, 4)`. Ergebnis `(0.8 · 4, 0.2 · 4, 0.2 · 4) = (3.2, 0.8, 0.8)`. Das ist über 1 und wird erst ganz am Ende in `ToBytes` begrenzt (siehe `Interval.Clamp`).

---

## 15. `Core/Camera.cs` (🆕 viel ★)

### `public class Camera` – Einstellungen und berechnete Felder

- **Was:** Die Kamera erzeugt für jedes Pixel Strahlen, fragt die Welt und schreibt das Bild. Seit Tag 7 ★ kann sie frei im Raum stehen, zoomen und unscharf werden. 🆕 Seit der Live-Vorschau ★ kann sie auch Bild für Bild (Durchgang für Durchgang) rechnen, seit den Lichtquellen ★ lässt sich der Himmel färben und abdunkeln.
- **Wie:** Drei Gruppen von Daten:
  - **Einstellungen** (öffentlich, mit `set`): `AspectRatio`, `ImageWidth`, `SamplesPerPixel`, `MaxDepth`, ★ `Vfov`, `LookFrom`, `LookAt`, `VUp`, `DefocusAngle`, `FocusDist`, 🆕 ★ `SkyColor`, `SkyStrength`, jeweils mit Standardwert.
  - 🆕 ★ **Nach außen lesbar, aber berechnet:** `ImageHeight` (nur `get`, liefert `_imageHeight`).
  - **Berechnet** (privat, mit `_`): `_imageHeight`, `_center`, `_pixel00Loc`, `_pixelDeltaU`, `_pixelDeltaV`, ★ `_u`, `_v`, `_w`, `_defocusDiskU`, `_defocusDiskV`.
- **Warum getrennt:** Der Nutzer stellt nur das ein, was ihn interessiert. Alles, was daraus folgt, rechnet die Kamera selbst aus. Niemand kann von außen eine unpassende Pixelhöhe setzen.
- 🆕 **Warum alle Einstellungen `{ get; set; }` sein müssen:** `System.Text.Json` liest die Kamera **direkt** aus der Szenen-Datei (siehe `SceneFile`). Es kann nur Eigenschaften mit `set` füllen. Neue Einstellungen wie `SkyStrength` funktionieren dadurch in der JSON sofort, ohne dass der Loader geändert werden muss.
- ★ **`_center` ist `LookFrom`:** Schon seit Tag 3 war `_center` ein Feld, obwohl es immer `(0, 0, 0)` war. An Tag 7 zahlte sich das aus: In `Initialize` steht einfach `_center = LookFrom`, und alle Stellen, die `_center` benutzen, funktionieren ohne Änderung weiter.

### ★ Die Einstellungen ab Tag 7 und ihre Standardwerte

| Einstellung | Standard | Bedeutung |
| --- | --- | --- |
| `Vfov` | `90f` | senkrechter Blickwinkel in Grad (Zoom) |
| `LookFrom` | `Vector3.Zero` | wo die Kamera steht |
| `LookAt` | `(0, 0, -1)` | wohin sie schaut |
| `VUp` | `Vector3.UnitY` = `(0, 1, 0)` | wo ungefähr „oben“ ist |
| `DefocusAngle` | `0f` | Öffnungswinkel der Linse in Grad, 0 = alles scharf |
| `FocusDist` | `10f` | Abstand zur scharfen Ebene |
| 🆕 `SkyColor` | `(0.5, 0.7, 1.0)` | Himmelsfarbe oben, nach unten Verlauf zu Weiß |
| 🆕 `SkyStrength` | `1f` | Helligkeit des Himmels, 0 = schwarze Nacht |

- **Warum genau diese Standards:** Mit `Vfov = 90`, `LookFrom = 0`, `LookAt = (0, 0, -1)`, `DefocusAngle = 0` und dem Standard-Himmel rechnet die Kamera **exakt dasselbe Bild** wie die Meilenstein-Kamera (siehe Zahlenbeispiel bei `Initialize`). Wer die neuen Einstellungen nicht setzt, merkt keinen Unterschied. `FocusDist` spielt dann keine Rolle, weil sich der Faktor herauskürzt (siehe unten).
- **Warum `Vector3.UnitY` und `new(0f, 0f, -1f)`:** `Vector3.UnitY` ist eine fertige Konstante für `(0, 1, 0)`. `new(...)` ohne Typnamen geht, weil C# den Typ aus der Eigenschaft kennt („target-typed new“).
- **Warum Grad und nicht Bogenmaß:** Menschen denken in Grad („20° Blickwinkel“). Umgerechnet wird erst in `Initialize`.
- 🆕 **Warum `SkyStrength`:** Mit Lampen sieht man das Licht erst richtig, wenn es dunkel ist. `SkyStrength = 0` macht den Himmel schwarz, dann kommt alles Licht nur noch aus den Lampen (Sonnensystem, Weihnachtsbaum, Tiefsee).

### 🆕 ★ `public int ImageHeight => _imageHeight` mit `[JsonIgnore]`

- **Was:** Die Bildhöhe, nach außen nur lesbar.
- **Wie:** Expression-Body `=>`, liefert das private Feld. Das Attribut `[System.Text.Json.Serialization.JsonIgnore]` steht darüber.
- **Warum nach außen:** Die Live-Vorschau muss wissen, wie groß das Fenster und der Puffer werden (`w * h`). Die Messung in `Program.cs` schreibt die Höhe in die Tabelle.
- **Warum nur `get`:** Die Höhe folgt aus `ImageWidth` und `AspectRatio`. Dürfte man sie setzen, könnten die drei Werte sich widersprechen.
- **Warum `[JsonIgnore]`:** Beim Speichern (`FinalSceneGenerator`) würde sonst `"imageHeight": 0` in der Datei landen. Das wäre verwirrend, denn beim Einlesen wird es sowieso ignoriert.
- **Achtung:** Der Wert stimmt erst nach `Initialize()`. Vorher ist er 0.

### `public int MaxDepth { get; set; } = 50`

- **Was:** Wie oft ein Strahl höchstens abprallen darf.
- **Wie:** Normale Einstellung, Standard `50` (wie im Buch). In der JSON kann man ihn pro Szene setzen.
- **Warum man ein Limit braucht:** `RayColor` ruft sich selbst auf. Zwischen zwei Kugeln kann ein Strahl sehr oft hin und her springen, in einer Glaskugel durch Totalreflexion sogar im Kreis. Ohne Limit würde der Aufruf-Stapel volllaufen (`StackOverflowException`).
- **Warum 50 reicht:** Bei matten Flächen bleibt nach 10 Abprallern kaum noch Licht übrig. Glas schluckt zwar nichts, aber die meisten Strahlen finden nach wenigen Durchgängen den Weg hinaus.

### 🆕 `public void Render(IHittable world, string path)` (★ parallel seit Tag 8)

- **Was:** Rendert das ganze Bild und speichert es als PNG.
- **Wie:** Zwei Teile:
  1. `Initialize()` aufrufen.
  2. **Teil 1, rechnen:** Ein Puffer `colors = new Vector3[ImageWidth * _imageHeight]`. `Parallel.For(0, _imageHeight, j => …)` verteilt die Zeilen auf alle CPU-Kerne. Pro Pixel `SamplesPerPixel` Strahlen erzeugen, Farben aufsummieren, durch die Anzahl teilen, in `colors[j * ImageWidth + i]` schreiben.
  3. **Teil 2, schreiben:** Leeres Bild `Image<Rgb24>` anlegen, für jedes Pixel `ToBytes(colors[…])` aufrufen und ins Bild setzen. Ordner anlegen, falls er fehlt, dann `SaveAsPng`.
- **Warum `Initialize()` hier und nicht im Konstruktor:** Die Einstellungen werden **nach** dem Konstruktor gesetzt (vom JSON-Loader oder mit `new Camera { … }`). Im Konstruktor wären es noch die Standardwerte.
- ★ **Warum `Parallel.For` über die Zeilen:** Jedes Pixel ist unabhängig von allen anderen. Ein Rechner mit 8 Kernen kann also 8 Zeilen gleichzeitig rechnen. Zeilen statt einzelner Pixel, weil jede Aufgabe genug Arbeit haben soll, sonst kostet das Verteilen mehr, als es bringt.
- ★ **Warum kein `lock` nötig ist:** Jede Zeile `j` schreibt nur in ihren eigenen Bereich `j * ImageWidth … j * ImageWidth + ImageWidth − 1`. Zwei Threads schreiben nie in dieselbe Stelle. `Random.Shared` ist selbst thread-sicher.
- ★ **Warum in zwei Teile getrennt:** Das ImageSharp-Bild ist nicht dafür gemacht, von vielen Threads gleichzeitig beschrieben zu werden. Der Puffer `Vector3[]` ist ein ganz normales Array, das geht. Das Schreiben ins Bild dauert außerdem nur Millisekunden, das muss nicht parallel sein.
- **Warum `j * ImageWidth + i`:** Das Bild ist zweidimensional, das Array eindimensional. Die Zeilen werden hintereinander gelegt: Zeile 0 belegt Plätze `0 … 399`, Zeile 1 die Plätze `400 … 799` usw. Beispiel: Pixel `(i = 5, j = 2)` liegt bei `2 · 400 + 5 = 805`.
- **Warum mitteln (Antialiasing):** Ein Pixel an einer Kugelkante ist teils Kugel, teils Himmel. Mit 100 Strahlen und z. B. 30 Treffern wird es eine Mischung aus 30 % Kugel und 70 % Himmel → glatte Kante.
- **Warum `using var image`:** Ein ImageSharp-Bild hält viel Speicher. `using` gibt ihn am Ende der Methode automatisch frei.
- **Warum `Directory.CreateDirectory`:** `SaveAsPng` scheitert, wenn der Ordner noch nicht existiert. Existiert er schon, macht der Aufruf nichts. `GetDirectoryName` kann bei einem Dateinamen ohne Ordner leer sein, darum die Prüfung davor.

### 🆕 ★ `public void RenderPass(IHittable world, Vector3[] accum)`

- **Was:** Ein **einziger Durchgang**: ein Strahl pro Pixel, das Ergebnis wird auf einen Summen-Puffer addiert. Gebaut für die Live-Vorschau.
- **Wie:** Wieder `Parallel.For` über die Zeilen, aber ohne innere Sample-Schleife: `accum[j * ImageWidth + i] += RayColor(GetRay(i, j), MaxDepth, world)`.
- **Warum nicht einfach `Render` mit 1 Sample:** `Render` speichert ein PNG und fängt jedes Mal bei 0 an. Die Vorschau will das Bild **verbessern**, während man zuschaut. Darum wird nur addiert. Die Vorschau teilt am Ende durch die Anzahl der Durchgänge (`passes`).
- **Warum der Puffer von außen kommt:** Der Puffer muss über viele Aufrufe hinweg leben. Die Vorschau legt ihn einmal an und löscht ihn (`Array.Clear`), wenn sich die Kamera bewegt.
- **Warum das Rauschen schnell weniger wird:** Nach `n` Durchgängen schwankt der Mittelwert nur noch um etwa `1/√n`. Nach 4 Durchgängen ist das Rauschen halb so stark, nach 100 nur noch ein Zehntel.

### 🆕 ★ `public static (byte R, byte G, byte B) ToBytes(Vector3 color)`

- **Was:** Wandelt eine fertig gemittelte Farbe in drei Bytes (0 … 255) um.
- **Wie:** Pro Kanal: `LinearToGamma`, dann `intensity.Clamp` auf `[0, 1]`, dann mal `255.999` und in `byte` umwandeln. Rückgabe als Tupel `(R, G, B)`.
- **Warum herausgezogen:** Bis Tag 7 stand das mitten in `Render`. Die Live-Vorschau braucht genau dieselbe Umrechnung für ihre Fenster-Pixel. Eine gemeinsame Methode verhindert, dass Vorschau und PNG unterschiedlich hell aussehen.
- **Warum `static`:** Sie braucht keine Felder der Kamera, nur die Farbe.
- **Warum ein Tupel:** Drei Werte auf einmal zurückgeben, ohne extra Typ. Aufruf: `var (r, g, b) = Camera.ToBytes(farbe);`.
- **Warum `255.999` statt `255` oder `256`:** Mit `256` würde aus der Farbe `1.0` der Wert `256`, und der passt nicht in ein `byte` (0…255). Mit `255` bekäme nur exakt `1.0` den Wert 255. `255.999` verteilt die Werte gleichmäßig und bleibt unter 256.
- **Warum erst mitteln, dann Gamma:** Licht addiert sich **linear**. Die Samples sind Lichtmengen, also muss man sie im linearen Raum mitteln. Gamma ist nur die letzte Übersetzung für den Bildschirm, darum ganz am Ende.
- **Warum erst Gamma, dann Clamp:** Die Wurzel aus einer Zahl > 1 ist immer noch > 1. Seit den Lampen kommen solche Werte wirklich vor. Der Clamp muss also nach dem Gamma kommen, damit am Ende sicher ≤ 1 rauskommt.
- **Zahlenbeispiel:** `(0.25, 1.0, 3.2)` → Gamma `(0.5, 1.0, 1.789)` → Clamp `(0.5, 1.0, 1.0)` → Bytes `(127, 255, 255)`.

### `private static float LinearToGamma(float x)`

- **Was:** Rechnet einen linearen Helligkeitswert in einen „Gamma-2“-Wert um, wie ihn Bildbetrachter erwarten.
- **Wie:** `x > 0 ? √x : 0`. Negative Werte (sollte es nicht geben) werden 0, sonst Wurzel.
- **Warum:** Bildschirme und PNG-Betrachter gehen davon aus, dass die gespeicherten Werte schon „gamma-korrigiert“ sind. Sie zeigen einen gespeicherten Wert `v` ungefähr mit Helligkeit `v²` an. Ohne Korrektur wirkt alles viel zu dunkel (siehe `tag04_diffus.png`). Mit Wurzel hebt sich das auf: `(√x)² = x`.
- **Zahlenbeispiel:** Linear `0.25` → `√0.25 = 0.5` → Pixelwert `127` statt `63`. Linear `0.5` → `0.707` → `181`.
- **Warum `MathF.Sqrt` statt `Math.Sqrt`:** `MathF` rechnet direkt mit `float`. `Math.Sqrt` würde nach `double` umwandeln und man müsste zurückcasten.

### 🆕 `public void Initialize()` – Schritt 1: Bildhöhe und Standort

- **Was:** Rechnet aus den Einstellungen alles Abgeleitete aus. Erster Schritt: Bildhöhe und Standort.
- **Wie:** `_imageHeight = Math.Max(1, (int)(ImageWidth / AspectRatio))` → `400 / 1.777 = 225`. Dann ★ `_center = LookFrom` → `(−2, 2, 1)`.
- 🆕 ★ **Warum jetzt `public`:** Bis Tag 7 rief nur `Render` die Methode auf. Die Live-Vorschau verändert `LookFrom` und `LookAt` bei jedem Tastendruck und rechnet dann mit `RenderPass` weiter, ohne `Render`. Sie muss `Initialize()` also selbst aufrufen, sonst stimmen `_u`, `_v`, `_w` und das Pixelraster nicht mehr zur neuen Position.
- **Warum zuerst:** `_imageHeight` wird gleich für die Viewport-Breite gebraucht.

### Schritt 2: Wie groß ist das Fenster? (★ `Vfov` → `viewportHeight`)

- **Was:** Aus dem Blickwinkel die Größe des Viewports („Fensters“) berechnen.
- **Wie:**
  1. `theta = Vfov * MathF.PI / 180f`: Grad in Bogenmaß.
  2. `h = MathF.Tan(theta / 2f)`.
  3. `viewportHeight = 2f * h * FocusDist`.
  4. `viewportWidth = viewportHeight * ImageWidth / _imageHeight`.
- **Warum Bogenmaß:** `MathF.Tan` rechnet in Bogenmaß (ein voller Kreis = 2π statt 360°). `MathF.Tan(90)` wäre ungefähr −2.0, ein völlig falsches Bild.
- **Warum `tan(θ/2)`:** Teilt man das Sichtfeld an der Mittellinie, entstehen zwei rechtwinklige Dreiecke. Ankathete = Abstand zum Fenster, Gegenkathete = halbe Fensterhöhe, Winkel an der Kamera = θ/2. tan = Gegenkathete / Ankathete, also halbe Höhe = `tan(θ/2) · Abstand`.
- **Warum `· FocusDist`:** Das Fenster steht nicht mehr im Abstand 1, sondern genau in der scharfen Ebene (Schritt 4). Doppelt so weit weg heißt doppelt so groß, damit derselbe Bildausschnitt herauskommt.
- **Zahlenbeispiel (Buch, `Vfov = 20`, `FocusDist = 3.4`):** `theta/2 = 10° = 0.175`, `h = tan(0.175) = 0.176`, `viewportHeight = 2 · 0.176 · 3.4 = 1.199`, `viewportWidth = 1.199 · 400 / 225 = 2.132`.
- **Zahlenbeispiel (alte Kamera, `Vfov = 90`, Abstand 1):** `h = tan(45°) = 1`, Höhe `2`, Breite `3.556`. Das sind genau die alten festen Werte. Waagerecht sieht man dabei `2 · atan(1.778) = 121.3°`, darum der starke Weitwinkel-Effekt der alten Bilder.
- **Warum Breite aus `ImageWidth / _imageHeight` und nicht aus `AspectRatio`:** Die Höhe wird auf eine ganze Zahl abgerundet. Das echte Verhältnis kann dann leicht von 16:9 abweichen. Nimmt man das echte Verhältnis, sind die Pixel genau quadratisch.

### Schritt 3: Die Kamera-Basis `_u`, `_v`, `_w` ★

- **Was:** Drei Pfeile mit Länge 1, die genau senkrecht aufeinander stehen: `_u` nach rechts, `_v` nach oben, `_w` nach hinten. Sie ersetzen die festen Achsen x, y, z der alten Kamera.
- **Wie:**
  1. `_w = Normalize(LookFrom − LookAt)`
  2. `_u = Normalize(Cross(VUp, _w))`
  3. `_v = Cross(_w, _u)`
- **Warum `_w` nach hinten:** `LookFrom − LookAt` zeigt vom Ziel zur Kamera. Die Kamera schaut also nach `−_w`. So ist es im Buch, und dann ergibt `Cross` die richtigen Richtungen (rechtshändiges Koordinatensystem wie x, y, z: Cross(x, y) = z).
- **Warum `Cross(VUp, _w)` für rechts:** Das Kreuzprodukt steht senkrecht auf beiden Pfeilen. Senkrecht auf „oben“ und senkrecht auf „hinten“ ist „rechts“ (oder „links“). Welches von beiden, entscheidet die Reihenfolge: `Cross(VUp, _w)` ist rechts, `Cross(_w, VUp)` wäre links und das Bild gespiegelt. Darum der Kommentar im Code.
- **Warum `_u` normalisieren:** Die Länge eines Kreuzprodukts ist `|a| · |b| · sin(Winkel)`. Schaut die Kamera schräg nach unten, stehen `VUp` und `_w` nicht im rechten Winkel, die Länge ist kleiner als 1. Ohne Normalize wäre das Fenster zu schmal und Kugeln würden zu Eiern.
- **Warum `_v` nicht normalisiert wird:** `_w` und `_u` haben Länge 1 und stehen senkrecht (sin 90° = 1). Ihr Kreuzprodukt hat dann automatisch Länge 1. Steht auch so im Code-Kommentar.
- **Warum nicht einfach `VUp` als `_v`:** `VUp` ist nur „ungefähr oben“. Schaut die Kamera schräg nach unten, muss das echte Oben nach vorne gekippt sein, sonst stünde es nicht senkrecht zur Blickrichtung.
- **Zahlenbeispiel (Buch):**
  - `LookFrom − LookAt = (−2, 2, 1) − (0, 0, −1) = (−2, 2, 2)`, Länge `√12 = 3.464` → `_w = (−0.577, 0.577, 0.577)`
  - `Cross((0, 1, 0), _w) = (1·0.577 − 0·0.577, 0·(−0.577) − 0·0.577, 0·0.577 − 1·(−0.577)) = (0.577, 0, 0.577)`, Länge `0.816` → `_u = (0.707, 0, 0.707)`
  - `_v = Cross(_w, _u) = (0.408, 0.816, −0.408)`, Länge 1
  - Probe: `_u·_v = 0`, `_u·_w = 0`, `_v·_w = 0` ✔
- **Achtung Sonderfall:** Schaut die Kamera genau senkrecht nach unten oder oben, liegt `VUp` auf `_w`. Dann ist `Cross(VUp, _w) = (0, 0, 0)`, und `Normalize` macht `NaN` daraus. In dem Fall ein anderes `VUp` setzen, z. B. `(0, 0, -1)`.

### Schritt 4: Das Pixelraster im Raum

- **Was:** Dieselben Vektoren wie seit Tag 2, nur jetzt in Richtung der Kamera-Basis statt entlang der festen Achsen.
- **Wie:**
  1. `viewportU = viewportWidth * _u` (Oberkante, links → rechts)
  2. `viewportV = viewportHeight * -_v` (linke Kante, oben → unten)
  3. `_pixelDeltaU = viewportU / ImageWidth`, `_pixelDeltaV = viewportV / _imageHeight`
  4. `viewportUpperLeft = _center − FocusDist * _w − viewportU / 2 − viewportV / 2`
  5. `_pixel00Loc = viewportUpperLeft + 0.5f * (_pixelDeltaU + _pixelDeltaV)`
- **Warum `-_v`:** Im Bild läuft `j` von oben nach unten, `_v` zeigt nach oben. Das Minus dreht das um, sonst stünde das Bild auf dem Kopf. Genau wie früher das Minus in `(0, −2, 0)`.
- **Warum `− FocusDist * _w`:** Die Kamera schaut nach `−_w`. Die Fenstermitte liegt also `FocusDist` weit vor der Kamera. Das ersetzt das alte `− (0, 0, focalLength)`. `focalLength` gibt es nicht mehr.
- **Warum halber Schritt:** Der Strahl soll durch die **Mitte** des Pixels gehen, nicht durch seine Ecke.
- **Zahlenbeispiel (Buch):**
  - `viewportU = 2.132 · (0.707, 0, 0.707) = (1.507, 0, 1.507)`
  - `viewportV = 1.199 · (−0.408, −0.816, 0.408) = (−0.489, −0.979, 0.489)`
  - `_pixelDeltaU = (0.0038, 0, 0.0038)`, `_pixelDeltaV = (−0.0022, −0.0044, 0.0022)`
  - Fenstermitte: `(−2, 2, 1) − 3.4 · (−0.577, 0.577, 0.577) = (−0.037, 0.037, −0.963)`, fast genau `LookAt`, weil `FocusDist` (3.4) fast gleich dem Abstand zum Ziel (3.464) ist.
  - `viewportUpperLeft = (−0.546, 0.526, −1.962)`, `_pixel00Loc = (−0.545, 0.524, −1.959)`
- **Probe mit der Meilenstein-Kamera:** `Vfov 90`, `LookFrom 0`, `LookAt (0, 0, −1)`, `FocusDist 1` → `_u = (1, 0, 0)`, `_v = (0, 1, 0)`, `_w = (0, 0, 1)`, `viewportU = (3.556, 0, 0)`, `viewportV = (0, −2, 0)`, `viewportUpperLeft = (−1.778, 1, −1)`. Exakt die alten Zahlen.
- **Warum `FocusDist` ohne Linse egal ist:** Wird `FocusDist` doppelt so groß, wird auch das Fenster doppelt so groß und steht doppelt so weit weg. Die Strahlen zeigen in genau dieselben Richtungen, nur ihre Länge ändert sich. Das Bild bleibt gleich.

### Schritt 5: Die Linsenscheibe (`_defocusDiskU`, `_defocusDiskV`) ★

- **Was:** Wie groß ist die Linse, und wie liegt sie im Raum?
- **Wie:**
  1. `defocusRadius = FocusDist * MathF.Tan(DefocusAngle / 2f * MathF.PI / 180f)`
  2. `_defocusDiskU = _u * defocusRadius`, `_defocusDiskV = _v * defocusRadius`
- **Warum diese Formel:** `DefocusAngle` ist der Kegel-Winkel, unter dem man von der Fokusebene aus die ganze Linse sieht. Halber Winkel, rechtwinkliges Dreieck: Radius = `tan(Winkel/2) · FocusDist`. Größerer Winkel = größere Linse = mehr Unschärfe.
- **Warum `_u` und `_v`:** Die Linse liegt quer zur Blickrichtung, also in der Ebene aus „rechts“ und „oben“ der Kamera.
- **Zahlenbeispiel (Buch):** `DefocusAngle = 10` → `tan(5°) = 0.0875`, `defocusRadius = 3.4 · 0.0875 = 0.297`. `_defocusDiskU = (0.210, 0, 0.210)`, `_defocusDiskV = (0.121, 0.243, −0.121)`.
- **Bei `DefocusAngle = 0`:** Radius 0. Die Werte werden zwar berechnet, aber `GetRay` benutzt die Linse dann gar nicht.

### `private Ray GetRay(int i, int j)` (★ Linse ab Tag 7)

- **Was:** Erzeugt einen Strahl durch eine **zufällige Stelle** innerhalb von Pixel `(i, j)`. ★ Mit Linse startet er an einer zufälligen Stelle auf der Linsenscheibe.
- **Wie:**
  1. Zwei Zufallszahlen `offX`, `offY` zwischen −0.5 und +0.5.
  2. `pixelSample = _pixel00Loc + (i + offX)·_pixelDeltaU + (j + offY)·_pixelDeltaV` (unverändert).
  3. ★ `origin = DefocusAngle <= 0f ? _center : DefocusDiskSample()`.
  4. ★ Strahl von `origin` zum `pixelSample`: `new Ray(origin, pixelSample - origin)`.
- **Warum zufällig im Pixel:** Mit festen Positionen würde man immer dieselben Stellen treffen und bekäme wieder Treppenstufen. Zufällig verteilte Strahlen decken das Pixel gleichmäßig ab (Antialiasing).
- **Warum ±0.5:** Ein Pixel ist genau einen Schritt breit. Von der Mitte aus reicht es einen halben Schritt nach links und einen halben nach rechts.
- ★ **Warum Tiefenunschärfe so funktioniert:** Alle Strahlen eines Pixels zielen auf (fast) **denselben Punkt im Fenster**, starten aber an verschiedenen Stellen der Linse. Das Fenster steht in der scharfen Ebene. Ein Gegenstand genau dort wird von allen Strahlen an derselben Stelle getroffen: scharf. Ein Gegenstand davor oder dahinter wird an verschiedenen Stellen getroffen, die Farben vermischen sich: unscharf.
- ★ **Warum `pixelSample - origin` und nicht `- _center`:** Der Strahl muss vom echten Startpunkt auf der Linse zum Zielpunkt zeigen. Mit `- _center` würden alle Strahlen parallel verschoben und hätten keinen gemeinsamen Punkt mehr. Dann wäre alles gleich unscharf, auch die Fokusebene.
- ★ **Warum `<= 0f`:** Ohne Linse spart man den Zufall und startet wie bisher im Kamerapunkt. `<=` fängt auch einen versehentlich negativen Winkel ab.
- **Warum `Random.Shared`:** Ein gemeinsamer Zufallsgenerator, nicht bei jedem Aufruf ein neuer. Er ist auch thread-sicher, das braucht 🆕 `Parallel.For` in `Render` und `RenderPass`.

### ★ `private Vector3 DefocusDiskSample()`

- **Was:** Ein zufälliger Startpunkt auf der Linsenscheibe um die Kamera.
- **Wie:** `p = MathUtil.RandomInUnitDisk()`, dann `_center + p.X * _defocusDiskU + p.Y * _defocusDiskV`.
- **Warum so:** `RandomInUnitDisk` liefert einen Punkt in einer flachen Scheibe mit Radius 1. `p.X` und `p.Y` sagen, wie weit nach rechts und oben. Mal `_defocusDiskU` / `_defocusDiskV` wird daraus der echte Abstand im Raum (Radius 0.297) in den Richtungen der Kamera.
- **Warum nicht `static`:** Die Methode braucht die Felder `_center`, `_defocusDiskU` und `_defocusDiskV` der Kamera.
- **Zahlenbeispiel (Buch):** `p = (0.3, −0.5, 0)` → `(−2, 2, 1) + 0.3 · (0.210, 0, 0.210) − 0.5 · (0.121, 0.243, −0.121) = (−2.000, 1.879, 1.124)`. Der Strahl startet also ein Stück unterhalb und seitlich vom Kamerapunkt.

### 🆕 `private Vector3 RayColor(in Ray ray, int depth, IHittable world)` – Schritt 1: Abbruch

- **Was:** Ist keine Tiefe mehr übrig, gibt es kein Licht.
- **Wie:** `if (depth <= 0) return Vector3.Zero;` (schwarz).
- **Warum schwarz:** Ein Strahl, der nach 50 Abprallern immer noch nicht im Himmel oder in einer Lampe ist, hat praktisch kein Licht mehr übrig. Das ist die **Abbruchbedingung** der Rekursion.
- 🆕 **Warum nicht mehr `static`:** Bis Tag 7 brauchte `RayColor` keine Felder der Kamera. Jetzt liest es `SkyColor` und `SkyStrength` (Schritt 3). Die gehören zu einer bestimmten Kamera, also darf die Methode nicht mehr `static` sein.

### 🆕 Schritt 2: Treffer → Material fragen (★ mit eigenem Licht)

- **Was:** Trifft der Strahl etwas, entscheidet das Material, was passiert. ★ Leuchtet das Material selbst, kommt sein Licht dazu.
- **Wie:**
  1. `world.Hit(ray, new Interval(0.001f, ∞), out var rec)`.
  2. ★ `emitted = rec.Material.Emitted(rec)`: bei Lampen `Emit`, sonst `(0, 0, 0)`.
  3. `rec.Material.Scatter(ray, rec, out var attenuation, out var scattered)`.
  4. Gibt `Scatter` `true` zurück: `return emitted + attenuation * RayColor(scattered, depth − 1, world)`.
  5. Gibt es `false` zurück: `return emitted` (Lampe: ihr Licht. Metall, das in die Kugel zeigt: 0 = verschluckt).
- **Warum `RayColor` so kurz ist:** Die Zeilen „Richtung = Normale + Zufall“ und „mal 0.5“ sind an Tag 5 ins Material umgezogen. `RayColor` weiß nicht, **wie** gestreut wird. Es fragt nur und rechnet weiter. Darum musste `RayColor` für Glas, Schachbrett und Lampen kaum geändert werden.
- ★ **Warum `emitted +`:** Licht addiert sich. Eine Lampe gibt ihr eigenes Licht ab, egal was dahinter ist. Weil `Emitted` bei allen anderen Materialien 0 liefert, ändert das Plus für sie nichts.
- **Warum `Vector3 * Vector3`:** In `System.Numerics` multipliziert das Kanal mal Kanal: `(a, b, c) * (x, y, z) = (a·x, b·y, c·z)`. Genau so funktioniert Farbe: Rot wird nur mit Rot verrechnet.
- **Warum `0.001` (Shadow Acne):** Unverändert seit Tag 4. Der neue Strahl startet genau auf der Oberfläche. Wegen Rundungsfehlern würde er sie sonst sofort wieder treffen. Bei Glas ist das besonders wichtig, weil der gebrochene Strahl direkt durch die Oberfläche hindurch weiterfliegt.
- **Zahlenbeispiel** (Strahl trifft die blaue Kugel, dann den Himmel):
  - Himmel liefert `(0.75, 0.85, 1.0)`.
  - Blaue Kugel: `(0, 0, 0) + (0.1, 0.2, 0.5) * (0.75, 0.85, 1.0) = (0.075, 0.17, 0.5)`.
  - Trifft derselbe Strahl vorher noch Glas: `(1, 1, 1) * (0.075, 0.17, 0.5)` bleibt gleich. Glas ändert nur die Richtung, nicht die Farbe.

### 🆕 Schritt 3: Kein Treffer → Himmel (★ `SkyColor`, `SkyStrength`)

- **Was:** Fliegt der Strahl ins Leere, liefert der Himmel das Licht.
- **Wie:** Richtung normalisieren, `a = 0.5 · (y + 1)`, dann `SkyStrength * Vector3.Lerp(Vector3.One, SkyColor, a)`.
- **Warum `Lerp`:** `Lerp(A, B, a) = (1 − a)·A + a·B`, ein gleitender Übergang. Unten (`a = 0`) Weiß, oben (`a = 1`) `SkyColor`. Das ist dieselbe Formel wie seit Tag 1, nur kürzer geschrieben.
- ★ **Warum `SkyColor` einstellbar:** Taste R in der Vorschau würfelt eine neue Himmelsfarbe, und jede JSON-Szene kann ihren eigenen Himmel haben (Synthwave lila, Tiefsee dunkelblau).
- ★ **Warum `SkyStrength` als Faktor:** `0` = Nacht, alles Licht kommt aus Lampen. `0.2` = Dämmerung. `1` = wie bisher.
- **Warum das wichtig ist:** Ohne Lampen ist der Himmel die **einzige Lichtquelle**. Jede Farbe im Bild ist dann Himmelslicht, das von den Materialien gefärbt, gespiegelt oder gebrochen wurde.

---

## 🆕 16. `Scenes/Vector3JsonConverter.cs` ★ Stretch Goal

### `public class Vector3JsonConverter : JsonConverter<Vector3>`

- **Was:** Bringt `System.Text.Json` bei, einen `Vector3` als `[x, y, z]` zu lesen und zu schreiben.
- **Wie:** Erbt von der .NET-Klasse `JsonConverter<Vector3>` und überschreibt `Read` und `Write`. Eingehängt wird er in `SceneLoader.Options`.
- **Warum nötig:** `X`, `Y`, `Z` sind bei `Vector3` **Felder**, keine Properties. `System.Text.Json` sieht standardmäßig nur Properties und würde `{}` schreiben, beim Lesen kämen nur Nullen heraus.
- **Warum `[x, y, z]` statt `{"x": …}`:** Kürzer und lesbarer, eine Kugel passt in eine Zeile: `"center": [0, -100.5, -1]`.

### `public override Vector3 Read(...)` und `private static float ReadZahl(...)`

- **Was:** Liest genau drei Zahlen zwischen `[` und `]`.
- **Wie:**
  1. Ist das aktuelle Zeichen kein `[` → `JsonException("Vektor muss so aussehen: [x, y, z]")`.
  2. Dreimal `ReadZahl`: ein Token weiter, muss eine Zahl sein, sonst Fehler.
  3. Danach muss `]` kommen, sonst Fehler „genau 3 Zahlen“.
- **Warum `ref Utf8JsonReader`:** Der Reader ist ein `struct`, der sich seine Position merkt. Mit `ref` wird **derselbe** Reader weitergeschoben. Ohne `ref` würde `ReadZahl` eine Kopie weiterschieben, und der Aufrufer stünde immer noch am Anfang.
- **Warum so genaue Fehlermeldungen:** Wer eine Szene von Hand schreibt, vertippt sich. „Vektor braucht genau 3 Zahlen“ hilft mehr als ein Absturz irgendwo tief im Rendern.
- **Beispiel:** `[1, 2]` → nach der 2 kommt `]` statt einer Zahl → „Vektor braucht genau 3 Zahlen: [x, y, z]“.

### `public override void Write(...)`

- **Was:** Schreibt einen Vektor als `[x, y, z]` in eine Zeile.
- **Wie:** `writer.WriteRawValue(string.Create(CultureInfo.InvariantCulture, $"[{value.X}, {value.Y}, {value.Z}]"))`.
- **Warum `WriteRawValue`:** Mit `WriteIndented = true` würde jede Zahl in eine eigene Zeile gesetzt. Als fertiger Rohtext bleibt der Vektor in einer Zeile.
- **Warum `InvariantCulture`:** Auf einem deutschen Windows würde `0.5` sonst als `0,5` geschrieben. Das Komma trennt in JSON aber die Werte, aus einem Vektor würden vier Zahlen.

---

## 🆕 17. `Scenes/SceneFile.cs` ★ Stretch Goal

### `public class SceneFile` mit `Camera`, `Materials`, `Objects`

- **Was:** Bildet eine Szenen-Datei **1 : 1** ab. Nur Daten, keine Logik.
- **Wie:**
  - `Camera Camera`: die echte `Camera`-Klasse, wird direkt eingelesen.
  - `Dictionary<string, MaterialData> Materials`: Materialien **mit Namen**.
  - `List<ObjectData> Objects`: die Objekte, die per Name auf ein Material zeigen.
- **Warum die Kamera direkt:** Die Kamera hat nur Einstellungen mit `get; set;`. `System.Text.Json` kann sie also ohne Zwischenklasse füllen. Was in der Datei fehlt, behält den Standardwert aus `Camera`.
- **Warum Materialien als Dictionary mit Namen:** Mehrere Kugeln können sich ein Material teilen (in `final.json` teilen sich alle kleinen Glaskugeln `"glas"`). Und Taste R findet die Materialien `"mitte"`, `"rechts"`, `"boden"` über den Namen.
- **Warum `= new()` und `= []`:** Fehlt ein Abschnitt in der Datei, ist er leer statt `null`. Der Loader muss dann nicht auf `null` prüfen.

### `public class MaterialData` und `public class ObjectData`

- **Was:** Ein Material bzw. ein Objekt aus der Datei, noch **ohne** Verhalten.
- **Wie:** `string Type` sagt, was es ist (`lambertian`, `metal`, `dielectric`, `checker`, `diffuseLight` bzw. `sphere`, `plane`). Alle anderen Felder sind **nullable** (`Vector3?`, `float?`).
- **Warum eine Klasse für alle Typen:** In JSON gibt es keine Klassenhierarchie. Es ist am einfachsten, alle möglichen Felder in eine Klasse zu packen. Welche gebraucht werden, entscheidet der Loader anhand von `Type`.
- **Warum `?` (nullable):** So erkennt der Loader, ob ein Feld **fehlt**. Ohne `?` stünde bei einem vergessenen `"albedo"` einfach `(0, 0, 0)` drin, und man bekäme eine schwarze Kugel statt einer Fehlermeldung.

---

## 🆕 18. `Scenes/SceneLoader.cs` ★ Stretch Goal

### `public record Scene(HittableList World, Camera Camera, Dictionary<string, IMaterial> Materials)`

- **Was:** Das, was der Loader zurückgibt: fertige Welt, fertige Kamera, fertige Materialien zum Nachschlagen per Name.
- **Wie:** Ein `record` in einer Zeile. C# baut daraus automatisch Konstruktor und Properties.
- **Warum `record`:** Es ist ein reiner Daten-Behälter für drei Werte. Ein `record` spart den ganzen Schreibkram einer Klasse.
- **Warum die Materialien mit zurückkommen:** Die Welt kennt nur Objekte, die Objekte kennen ihr Material. Um gezielt „das Material namens mitte“ umzufärben (Taste R), braucht `Program` die Namen.

### `public static readonly JsonSerializerOptions Options`

- **Was:** Die gemeinsamen Einstellungen für Lesen und Schreiben.
- **Wie und warum, Zeile für Zeile:**
  - `PropertyNamingPolicy = CamelCase`: in C# `Vfov`, in der Datei `"vfov"`. So sieht JSON üblicherweise aus.
  - `PropertyNameCaseInsensitive = true`: beim Lesen ist die Schreibweise egal, `"VFov"` geht auch.
  - `ReadCommentHandling = Skip`: `// Kommentare` in der Datei sind erlaubt. Normales JSON kennt keine Kommentare.
  - `AllowTrailingCommas = true`: ein Komma nach dem letzten Eintrag ist kein Fehler. Passiert beim Kopieren von Zeilen ständig.
  - `DefaultIgnoreCondition = WhenWritingNull`: nicht gesetzte Felder (`null`) werden beim Speichern weggelassen. Sonst stünde bei jeder Kugel `"point": null, "normal": null`.
  - `WriteIndented = true`: eingerückt, damit man die Datei lesen kann.
  - `Converters = { new Vector3JsonConverter() }`: Vektoren als `[x, y, z]`.
- **Warum `static readonly`:** Die Optionen werden einmal angelegt und dann immer wieder benutzt. .NET merkt sich darin intern, wie es Typen liest. Jedes Mal neue Optionen anzulegen wäre langsam.

### `public static Scene Load(string path)`

- **Was:** Liest eine JSON-Datei und baut daraus eine fertige `Scene`.
- **Wie:**
  1. `File.ReadAllText`, dann `JsonSerializer.Deserialize<SceneFile>`. Kommt `null` heraus (leere Datei), `InvalidDataException`.
  2. **Materialien bauen:** für jeden Eintrag `BuildMaterial(name, m)` → `Dictionary<string, IMaterial>`.
  3. **Objekte bauen:** für jedes Objekt das Material per Name suchen (`TryGetValue`). Gibt es den Namen nicht → Fehler mit Liste aller vorhandenen Namen. Sonst `BuildObject` und `world.Add`.
  4. **Kamera:** ist schon fertig eingelesen.
  5. `return new Scene(world, file.Camera, materials)`.
- **Warum erst Materialien, dann Objekte:** Ein Objekt braucht sein fertiges Material im Konstruktor (`new Sphere(center, radius, material)`). Also müssen alle Materialien vorher da sein.
- **Warum die Fehlermeldung alle Namen auflistet:** Tippfehler wie `"gals"` statt `"glas"` sieht man so sofort: „Material "gals" gibt es nicht. Vorhanden: boden, mitte, glas, blase, rechts“.

### `private static IMaterial BuildMaterial(...)` und `private static IHittable BuildObject(...)`

- **Was:** Machen aus einem Daten-Eintrag ein echtes Objekt.
- **Wie:** Ein `switch`-Ausdruck auf `Type`:
  - `"lambertian"` → `new Lambertian(Pflicht(m.Albedo, …))`
  - `"metal"` → `new Metal(Pflicht(m.Albedo, …), m.Fuzz ?? 0f)`
  - `"dielectric"` → `new Dielectric(Pflicht(m.RefractionIndex, …))`
  - `"checker"` → `new Checker(Pflicht(m.Albedo, …), m.Feld ?? 0.5f, m.Albedo2 ?? default)`
  - `"diffuseLight"` → `new DiffuseLight(Pflicht(m.Emit, …))`
  - `"sphere"` → `new Sphere(…)`, `"plane"` → `new Plane(…)`
  - alles andere (`_`) → Fehler „unbekannter Typ“.
- **Warum `Pflicht(...)` und `?? Standard`:** Zwei Sorten Felder. **Pflicht** (z. B. `albedo`): fehlt es, gibt es eine klare Fehlermeldung. **Optional** (z. B. `fuzz`): fehlt es, nimmt `??` einen Standardwert. `a ?? b` heißt „`a`, außer `a` ist `null`, dann `b`“.
- **Warum hier die einzige Stelle mit Typnamen:** Nur der Loader weiß, dass `"metal"` zur Klasse `Metal` gehört. Kamera und Welt arbeiten weiter nur mit `IMaterial` und `IHittable`. Ein neues Material braucht also: eine neue Klasse, ein Feld in `MaterialData` (falls nötig) und eine Zeile hier.

### `private static T Pflicht<T>(T? wert, string wo, string feld) where T : struct`

- **Was:** Gibt den Wert zurück, wenn er da ist, sonst eine Fehlermeldung.
- **Wie:** `wert ?? throw new InvalidDataException($"{wo}: \"{feld}\" fehlt")`.
- **Warum generisch (`<T>`):** Dieselbe Prüfung für `Vector3?` und `float?`. Ohne Generics bräuchte man zwei fast gleiche Methoden.
- **Warum `where T : struct`:** `T?` bedeutet bei Werttypen „`Nullable<T>`“. Damit C# das richtig versteht, muss feststehen, dass `T` ein Werttyp ist.
- **Beispiel:** `{ "type": "lambertian" }` ohne Farbe → „Material "mitte": "albedo" fehlt“.

### `public static void Save(SceneFile file, string path)`

- **Was:** Der umgekehrte Weg: `SceneFile` → JSON-Datei.
- **Wie:** `File.WriteAllText(path, JsonSerializer.Serialize(file, Options))`.
- **Warum:** Wird vom `FinalSceneGenerator` benutzt. Gleiche `Options` wie beim Lesen, also kann der Loader jede gespeicherte Datei sicher wieder einlesen.

---

## 🆕 19. `Scenes/FinalSceneGenerator.cs` ★ Stretch Goal

### `public static void Write(string path)`

- **Was:** Baut die Titelbild-Szene aus dem Buch (Kapitel 14: drei große Kugeln und ein Raster aus vielen kleinen) und speichert sie als `final.json`.
- **Wie:**
  1. `var rng = new Random(42)`: Zufall mit **festem Seed**.
  2. Kamera wie im Buch: `Vfov 20`, `LookFrom (13, 2, 3)`, `LookAt (0, 0, 0)`, `DefocusAngle 0.6`, `FocusDist 10`. Zum Testen erst `ImageWidth 400`, `SamplesPerPixel 10`.
  3. Boden und drei große Kugeln (Glas, matt braun, Metall).
  4. Doppelschleife `a, b` von −11 bis 10: je eine kleine Kugel mit zufälligem Versatz. Liegt sie in der großen Metallkugel, wird sie übersprungen (`continue`).
  5. Zufall entscheidet: 80 % matt, 15 % Metall, 5 % Glas.
  6. `SceneLoader.Save(scene, path)`.
- **Warum fester Seed:** Mit `new Random(42)` kommen bei jedem Lauf dieselben „Zufallszahlen“. Die Szene sieht also immer gleich aus, und man kann Bilder vergleichen.
- **Warum `MathF.Round(…, 2)`:** Zwei Nachkommastellen reichen fürs Auge, und die JSON-Datei bleibt lesbar (`0.37` statt `0.3712894`).
- **Warum `Farbe() * Farbe()`:** Zwei Zufallsfarben multipliziert ergeben eher dunklere, kräftigere Farben. So steht es im Buch.
- **Warum alle Glaskugeln `"glas"` teilen:** Glas hat nur den Brechungsindex 1.5, es gibt nichts Individuelles. Matte und Metall-Kugeln bekommen je ein eigenes Material `k_a_b`, weil jede eine andere Farbe hat.
- **Warum als Generator und nicht direkt rendern:** Die Szene liegt danach als Datei vor. Man kann sie mit jedem Programmteil benutzen (PNG, Live-Vorschau) und von Hand nachbessern.

---

## 🆕 20. JSON-Szenendateien (`Scenes/JSON_Files/`) ★ Stretch Goal

### Aufbau am Beispiel `demo.json`

```jsonc
{
  // Die Szene von Tag 7: Glaskugel mit Luftblase, blaue Mitte, Gold rechts
  "camera": { "imageWidth": 400, "samplesPerPixel": 100, "vfov": 20,
              "lookFrom": [-2, 2, 1], "lookAt": [0, 0, -1], "defocusAngle": 10, "focusDist": 3.4 },
  "materials": {
    "boden":  { "type": "checker",    "albedo": [0.8, 0.8, 0.0], "feld": 0.5 },
    "mitte":  { "type": "lambertian", "albedo": [0.1, 0.2, 0.5] },
    "glas":   { "type": "dielectric", "refractionIndex": 1.5 },
    "blase":  { "type": "dielectric", "refractionIndex": 0.6667 },
    "rechts": { "type": "metal",      "albedo": [0.8, 0.6, 0.2], "fuzz": 1.0 }
  },
  "objects": [
    { "type": "sphere", "center": [0, -100.5, -1], "radius": 100, "material": "boden" },
    { "type": "sphere", "center": [-1, 0, -1],     "radius": 0.5, "material": "glas" },
    …
  ]
}
```

(Kamera hier gekürzt, in der echten Datei stehen alle Werte.)

- **Was:** Eine Szene ist reiner Text. Kamera, Materialien und Objekte stehen in drei Abschnitten.
- **Warum das ein großer Schritt ist:** Bis Tag 7 stand die Szene fest in `Program.cs`. Jede Änderung hieß: Code ändern, neu bauen. Jetzt reicht es, eine Datei zu bearbeiten. So sind die zehn Szenen (Sonnensystem, Synthwave, Weihnachtsbaum, Spiegelkabinett, Tiefsee, Atom, Billard, DNA, Kugelpyramide, Seifenblasen) und die 720 Einzelbilder der Animation entstanden, ohne eine Zeile C# zu ändern.
- **Besondere Dateien:** `demo.json` (Standard ohne Argument), `live.json` (Standard mit `--live`), `final.json` (vom Generator), `messung.json` (für `--messung`), `lampe.json`/`lampen.json` (Lichtquellen-Tests), Ordner `sonnensystem_anim/` (720 Bilder der Animation).

---

## 🆕 21. `Preview/LivePreview.cs` ★ Stretch Goal (Bonus-Tag 7)

### `public static void Run(IHittable world, Camera camera, Action beiR, Action<float> beiHelligkeit)`

- **Was:** Öffnet ein Fenster und zeigt das Bild, **während** es entsteht. Mit Tasten kann man die Kamera bewegen, Farben würfeln, Lampen dimmen und zoomen.
- **Wie:** Grundgerüst mit **Raylib** (Paket `Raylib-cs`):
  1. `camera.Initialize()`, dann Breite `w` und Höhe `h` aus der Kamera.
  2. Zwei Puffer: `accum` (`Vector3[w * h]`, Summe aller Durchgänge) und `pixels` (`Color[w * h]`, fertige Bytes fürs Fenster).
  3. Fenster öffnen (`InitWindow`), 60 FPS als Ziel, eine leere Textur anlegen.
  4. Schleife bis Esc oder Fenster zu (`WindowShouldClose`): Tasten auswerten → einen Durchgang rechnen → zeichnen.
  5. Am Ende Textur freigeben, Fenster schließen.
- **Warum `Action` und `Action<float>` als Parameter:** Die Vorschau soll nicht wissen, **welche** Materialien es gibt und wie man sie umfärbt. Das weiß `Program`. Darum gibt `Program` zwei Funktionen mit: „das tun bei Taste R“ und „das tun, wenn die Helligkeit sich um Faktor x ändert“. Die Vorschau ruft sie nur auf. So bleibt `LivePreview` unabhängig von Szene und Materialnamen.
- **Warum eine Textur:** Eine Textur liegt im Speicher der Grafikkarte. `UpdateTexture` schiebt die neuen Pixel einmal pro Durchgang hoch, `DrawTexture` zeichnet sie sehr schnell. Pixel einzeln zu zeichnen wäre viel zu langsam.
- **Warum `SetWindowPosition(0, 30)`:** Ist das Bild größer als der Bildschirm (1920er-Szene auf einem Laptop), setzt Raylib das Fenster sonst weit daneben. 30 Pixel Platz für die Titelleiste.

### Bewegung: `dt`, WASD und Pfeiltasten

- **Was:** WASD verschiebt die Kamera (wie in einem Spiel), die Pfeiltasten drehen den Blick.
- **Wie:**
  - `dt = GetFrameTime()`: Sekunden seit dem letzten Bild. `schritt = 2 · dt` (2 Einheiten pro Sekunde), `winkel = π/3 · dt` (60° pro Sekunde).
  - `forward = Normalize(LookAt − LookFrom)`, `right = Normalize(Cross(forward, VUp))`, `abstand = |LookAt − LookFrom|`.
  - **WASD:** `weg` aus ±`forward` und ±`right` zusammenzählen, dann `LookFrom` **und** `LookAt` um `schritt · weg` verschieben.
  - **← / →:** `forward` um die `VUp`-Achse drehen (`Quaternion.CreateFromAxisAngle(VUp, ±winkel)`).
  - **↑ / ↓:** `forward` um die `right`-Achse drehen (neigen).
  - Danach `LookAt = LookFrom + abstand · forward`.
- **Warum `· dt`:** Ohne `dt` wäre die Bewegung pro **Bild** gleich groß. Ein schneller Rechner mit 60 FPS würde sich dann sechsmal so schnell bewegen wie einer mit 10 FPS. Mit `dt` ist die Bewegung pro **Sekunde** gleich.
- **Warum bei WASD beide Punkte verschieben:** Würde man nur `LookFrom` verschieben, würde die Kamera beim Laufen auf den alten Punkt zielen und sich dabei drehen. Beide zusammen verschoben heißt: laufen, Blickrichtung bleibt.
- **Warum ein Quaternion:** Ein Quaternion beschreibt eine Drehung um eine beliebige Achse. `Vector3.Transform(forward, q)` dreht den Vektor. Das ist einfacher und stabiler, als die Drehmatrix selbst aufzuschreiben.
- **Warum `abstand` merken:** `LookAt` soll nach dem Drehen genauso weit weg sein wie vorher, sonst verschiebt sich mit `FocusDist` die Schärfe.
- **Achtung, ohne Begrenzung:** Neigt man so weit, dass `forward` genau nach oben oder unten zeigt, liegt `forward` auf `VUp`. Dann ist `Cross(forward, VUp) = 0`, `Normalize` liefert `NaN`, und das Bild wird schwarz. Die Neigung ist im Endstand nicht begrenzt. Max wollte den Effekt erst live sehen, eine Grenze von ±85° war als möglicher Zusatzschritt geplant (siehe auch Sonderfall bei `Initialize` Schritt 3).

### Bild zurücksetzen: `bewegt`, `Array.Clear(accum)`, `passes = 0`

- **Was:** Hat sich etwas geändert (Kamera, Farben, Helligkeit, Zoom), fängt das Bild von vorne an.
- **Wie:** `camera.Initialize()` (falls die Kamera sich geändert hat), `Array.Clear(accum)`, `passes = 0`.
- **Warum:** Im Puffer stecken Summen von Strahlen mit der **alten** Einstellung. Rechnet man weiter, mischen sich altes und neues Bild, man sieht Schlieren. Löschen und neu anfangen ist sauber.

### Tasten R, +, −, *

- **Was:**
  - **R:** ruft `beiR()` auf, `Program` würfelt neue Farben.
  - **+ / −:** Lampen 15 % heller / dunkler (`neu *= 1.15f` bzw. `/= 1.15f`), begrenzt auf 5 % … 2000 %.
  - **\*:** Blickwinkel in Stufen 20° → 45° → 90° → 20°.
- **Wie:** `IsKeyPressed(KeyboardKey.R)` für R. Für `+`, `-`, `*` eine Schleife über `GetCharPressed()`, bis `0` kommt.
- **Warum `IsKeyPressed` und nicht `IsKeyDown`:** `IsKeyDown` ist bei **jedem** Bild wahr, solange die Taste gedrückt ist. Bei 60 FPS würde ein kurzer Druck 5-mal würfeln. `IsKeyPressed` meldet nur den Moment des Drückens.
- **Warum `GetCharPressed` für + − \*:** `KeyboardKey` kennt nur die Tasten eines **US**-Layouts. Auf einer deutschen Tastatur liegt `+` woanders. `GetCharPressed` liefert das **getippte Zeichen**, egal wo die Taste liegt.
- **Warum `beiHelligkeit(neu / helligkeit)`:** Weitergegeben wird nur die **Änderung** (z. B. `1.15`). `Program` multipliziert jede Lampe damit. So bleibt jeder Farbton erhalten, nur die Helligkeit ändert sich.

### Ein Durchgang pro Bild, dann zeichnen

- **Was:** Solange noch nicht `SamplesPerPixel` Durchgänge geschafft sind, wird gerechnet. Danach steht das Bild still.
- **Wie:**
  1. `camera.RenderPass(world, accum)`, `passes++`.
  2. Für jedes Pixel `Camera.ToBytes(accum[k] / passes)` → `pixels[k]`.
  3. `UpdateTexture(texture, pixels)`.
  4. Zeichnen: Textur, dazu Text mit Samples, FPS, Lampen-Helligkeit in Prozent und `Vfov`.
- **Warum `accum / passes`:** Im Puffer steht die **Summe**. Durch die Anzahl geteilt ergibt den Durchschnitt, genau wie bei den Samples in `Render`.
- **Warum aufhören bei `SamplesPerPixel`:** Das Bild ist dann so gut wie ein normales PNG. Weiterrechnen würde nur noch Strom kosten.
- **Warum `ToBytes` von der Kamera:** Vorschau und PNG sollen exakt gleich aussehen (gleiches Gamma, gleicher Clamp).

---

## 🆕 22. `Program.cs` (★ fast komplett neu)

`Program.cs` nutzt **Top-Level-Statements**: kein `class Program`, kein `Main`, der Code steht direkt in der Datei. `return 0` heißt „alles gut“, `return 1` heißt „Fehler“ (das sieht z. B. das Animations-Skript).

### Meilenstein-Fassung (Stand `dcfdcf8`, zum Vergleich)

- **Was:** Vier Materialien (gelb matt, blau matt, Silber Fuzz 0.3, Gold Fuzz 1.0), vier Kugeln, eine Kamera mit `ImageWidth = 400` und `MaxDepth = 50`, dann `camera.Render(world, "Raytracer/renders/tag05_metall2.png")`.
- **Warum es so einfach war:** Szene und Dateiname standen fest im Code. Für eine andere Szene musste man den Code ändern. Genau das lösen die Stretch Goals mit JSON-Dateien und Startargumenten.

### ★ Startargumente auswerten

- **Was:** Was das Programm tun soll, steht in der Befehlszeile:
  - `dotnet run --project Raytracer -- [szene.json] [bild.png]` → Bild rendern
  - `… -- [szene.json] --live` → Live-Vorschau
  - `… -- --generate-final` → `final.json` erzeugen
  - `… -- --messung` → Messtabelle von Tag 8
- **Wie:**
  1. `--generate-final` → `FinalSceneGenerator.Write(…)`, `return 0`.
  2. `--messung` → Messung (siehe unten), `return 0`.
  3. Sonst: `dateien = args.Where(a => !a.StartsWith("--"))`. Das erste ist die Szene, das zweite das Bild.
  4. Keine Szene angegeben → `live.json` (mit `--live`) bzw. `demo.json`.
  5. Kein Bild angegeben → `Raytracer/renders/<Szenenname>.png`.
- **Warum `--` vor den Argumenten:** `dotnet run` hat eigene Optionen. Alles nach `--` wird an unser Programm weitergereicht.
- **Warum „alles ohne `--` ist ein Dateiname“:** So ist die Reihenfolge von Schaltern egal. `demo.json --live` und `--live demo.json` funktionieren gleich.
- **Warum der Bildname aus dem Szenennamen:** `atom.json` wird automatisch `atom.png`. Man muss nichts doppelt tippen, und Bilder überschreiben sich nicht gegenseitig.

### ★ Szene laden mit Fehlerbehandlung

- **Was:** `SceneLoader.Load(szenePfad)` in einem `try`.
- **Wie:** `catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException or JsonException or InvalidDataException)` → Meldung auf `Console.Error`, `return 1`.
- **Warum nur diese vier:** Das sind die erwartbaren Fehler: Datei fehlt, Ordner fehlt, JSON kaputt, Inhalt falsch (unsere eigenen Meldungen aus `Pflicht` usw.). Alles andere wäre ein echter Programmfehler und soll laut abstürzen, damit man ihn sieht.
- **Warum `when (… or …)`:** Ein Ausnahmefilter. Er fängt nur die genannten Typen, ohne vier gleiche `catch`-Blöcke.

### ★ Rendern oder Live-Vorschau

- **Was:** Ohne `--live`: `Stopwatch` starten, `camera.Render(scene.World, bildPfad)`, Zeit ausgeben. Mit `--live`: `LivePreview.Run(scene.World, camera, beiR, beiHelligkeit)`.
- **Wie bei der Vorschau:** Die beiden Funktionen werden als **Lambdas** (`() => { … }` und `faktor => { … }`) direkt im Aufruf geschrieben.
  - **`beiR`:** `mitte` und `rechts` bekommen eine Zufallsfarbe. Boden und Himmel werden gemeinsam gewürfelt, bis sich ihre Farbtöne klar unterscheiden. Alle Lampen bekommen einen neuen Farbton bei gleicher Helligkeit.
  - **`beiHelligkeit`:** jede Lampe `lampe.Emit *= faktor`.
- **Warum `GetValueOrDefault("mitte")`:** Nicht jede Szene hat ein Material namens `mitte`. Dann kommt `null`, und `Umfaerben` macht einfach nichts. Kein Absturz.
- **Warum `OfType<DiffuseLight>()`:** Holt aus allen Materialien nur die Lampen, egal wie sie heißen.
- **Warum bei Lampen „stärkster Kanal bleibt“:** `staerke = Max(R, G, B)` merkt sich die Helligkeit. Neuer Farbton `ton` (Werte 0.3 … 1) hoch 3, mal `staerke`. So bleibt die Lampe gleich hell, nur die Farbe wechselt. Hoch 3 macht die Farben kräftiger, sonst lägen bei hellen Lampen alle Kanäle über 1 und alles würde weiß.

### ★ Die Messung (`--messung`, Tag 8)

- **Was:** Rendert `messung.json` in allen Kombinationen aus Breite (400 … 2560), Tiefe (10, 50) und Samples (10 … 200) und schreibt eine Markdown-Tabelle mit den Zeiten.
- **Wie:**
  1. Fünfmal **Aufwärmen** mit einem kleinen Bild, zählt nicht mit.
  2. Drei verschachtelte `foreach`-Schleifen setzen `ImageWidth`, `MaxDepth`, `SamplesPerPixel`.
  3. Kleine Bilder dreimal messen, große einmal. Bei drei Werten zählt der **Median** (sortieren, mittleren nehmen).
- **Warum Aufwärmen:** .NET übersetzt den Code beim ersten Lauf nur schnell und optimiert ihn erst nach ein paar Durchläufen richtig („Tiered JIT“). Ohne Aufwärmen wäre die erste Messung zu langsam.
- **Warum Median statt Durchschnitt:** Läuft nebenbei kurz ein anderes Programm, ist ein Messwert viel zu hoch. Der Durchschnitt würde davon verfälscht, der Median nicht.

### ★ Helfer für Taste R (`static` lokale Funktionen)

- **`Umfaerben(IMaterial? material, Vector3 farbe)`:** `switch` mit Typmustern: `case Lambertian l: l.Albedo = farbe;` usw. für `Metal` und `Checker`. Glas und Lampen haben keine Albedo → nichts tun. Darum mussten die Albedos `{ get; set; }` bekommen.
- **`ZufallsFarbe()`:** jeder Kanal zufällig 0 … 1.
- **`ZufallsFarbton(float min)`:** ein Kanal `1`, einer `min`, einer dazwischen, zufällig auf R, G, B verteilt (`Random.Shared.Shuffle`). So kommt nie Grau oder Schwarz heraus. Großes `min` = blass (Himmel), kleines = kräftig (Lampen).
- **`AehnlicherFarbton(Vector3 a, Vector3 b)`:** zieht von beiden Farben den Grauanteil (Mittelwert) ab, übrig bleibt die „Richtung“ des Farbtons. Ist das Skalarprodukt ≥ 0, liegen die Töne höchstens 90° auseinander → zu ähnlich, nochmal würfeln.
- **Warum `boden * himmel`:** Der Boden wird vom Himmel beleuchtet. Wie er im Bild aussieht, ist Bodenfarbe mal Himmelsfarbe. Verglichen wird also das, was man wirklich sieht.

---

## 23. `Raytracer.csproj` (🆕 ★ Raylib-cs)

### `SixLabors.ImageSharp` Version `3.1.12` und `NoWarn`

- **Was:** Die Projektdatei sagt, welches .NET benutzt wird (`net10.0`) und welche Pakete geladen werden. Für die PNG-Ausgabe ist das ImageSharp.
- **Wie:** `<PackageReference Include="SixLabors.ImageSharp" Version="3.1.12" />`. Dazu `<NoWarn>$(NoWarn);NU1902;NU1903</NoWarn>`.
- **Warum 3.1.12 (bewusst):** Version 4.x verlangt eine Lizenzdatei. Für das, was der Raytracer braucht (`Image<Rgb24>`, Pixel setzen, `SaveAsPng`), verhalten sich die Versionen gleich.
- **Warum `NoWarn`:** NuGet meldet für diese Version bekannte Sicherheitslücken (Warnungen `NU1902`/`NU1903`). Die betreffen das **Einlesen** fremder Bilddateien. Der Raytracer liest keine Bilder ein, er schreibt nur PNGs. Das steht auch als Kommentar in der Datei.
- **Merke:** Würde das Programm später Bilder laden (z. B. Texturen), sollte man die Warnungen wieder einschalten und die Version prüfen.

### 🆕 ★ `Raylib-cs` Version `8.1.0`

- **Was:** C#-Anbindung an **Raylib**, eine kleine Bibliothek für Fenster, Tastatur und Grafik.
- **Warum Raylib:** Für die Live-Vorschau braucht man nur: Fenster öffnen, Bild zeigen, Tasten abfragen. Raylib kann genau das mit sehr wenig Code, ohne großes UI-Framework.
- **Warum es den Meilenstein nicht stört:** Ohne `--live` wird Raylib gar nicht aufgerufen, das PNG-Rendern funktioniert wie vorher.

---

## 🆕 24. Die Animation (außerhalb des C#-Codes) ★ Stretch Goal

- **Was:** Ein 30-Sekunden-Video des Sonnensystems (720 Bilder bei 24 Bildern pro Sekunde). Der C#-Code wurde dafür **nicht** geändert.
- **Wie:** Drei Schritte, jeder mit einem eigenen Werkzeug:
  1. **`anim.py`** (Python, mit `helpers.py`): rechnet für jedes Bild die Positionen der Planeten aus (Umlaufzeit nach Kepler, `ω ~ d^−1.5`) und schreibt `frame_000.json … frame_719.json` nach `Scenes/JSON_Files/sonnensystem_anim/`.
  2. **`render_animation.ps1`** (PowerShell): baut das Programm einmal im Release-Modus und ruft die `Raytracer.exe` für jede JSON-Datei auf. Schon fertige Bilder werden übersprungen, man kann also abbrechen und später weitermachen. Es zeigt, wie viele Minuten noch fehlen.
  3. **ffmpeg**: setzt die PNGs zu einem MP4 zusammen.
- **Warum das so einfach ging:** Weil Szenen JSON-Dateien sind und `Program` Szene und Bildname als Argumente nimmt. Jedes Werkzeug, das Text schreiben kann, kann jetzt Szenen erzeugen.
- **Warum die `.exe` direkt statt `dotnet run`:** `dotnet run` prüft bei jedem Aufruf, ob neu gebaut werden muss. Bei 720 Aufrufen kostet das spürbar Zeit.
- **Die Spiegelkabinett-Animation** entstand genauso. Für sie bekam `Checker` die zweite Farbe `Albedo2`.

---

## 🆕 Wie alles zusammenspielt (ein Pixel, von oben nach unten)

1. `Program` liest die Startargumente und lädt mit `SceneLoader.Load` die JSON-Szene ★. Der Loader baut die Materialien, dann die Objekte (`Sphere`, `Plane` ★) in eine `HittableList`, die Kamera kommt fertig aus der Datei. *(Meilenstein: `Program` baut die Welt von Hand.)*
2. Ohne `--live`: `camera.Render(world, path)`. Mit `--live` ★: `LivePreview.Run`, die pro Bild `camera.RenderPass` aufruft.
3. `Initialize` rechnet Bildhöhe, ★ Fenstergröße aus `Vfov` und `FocusDist`, ★ Basis `_u`, `_v`, `_w`, das Pixelraster und ★ die Linsenscheibe.
4. ★ `Parallel.For` verteilt die Zeilen auf alle Kerne. Pro Pixel erzeugt `GetRay` einen `Ray` mit kleinem Zufallsversatz im Pixel, ★ Start an einer zufälligen Stelle der Linse.
5. `RayColor(ray, MaxDepth, world)` fragt `world.Hit(...)` mit Bereich `(0.001, ∞)`. Die `HittableList` fragt jedes Objekt, das nächste gewinnt. Das Objekt füllt den `HitRecord` samt `Material`.
6. `RayColor` fragt das Material:
   - ★ `Emitted`: eigenes Licht (nur `DiffuseLight`).
   - `Scatter`:
     - `Lambertian`: zufällige Richtung um die Normale, Farbe = Albedo.
     - ★ `Checker`: wie `Lambertian`, Farbe je nach Feld.
     - `Metal`: spiegeln + Fuzz, Farbe = Albedo, eventuell verschluckt.
     - ★ `Dielectric`: Totalreflexion prüfen, Schlick würfeln, dann spiegeln oder `Refract`. Farbe = (1, 1, 1).
     - ★ `DiffuseLight`: Ende des Pfads.
7. Ergebnis `emitted + attenuation · RayColor(scattered, depth − 1, world)`, kanalweise.
8. Das wiederholt sich, bis der Strahl in den Himmel fliegt (★ `SkyStrength · Lerp(Weiß, SkyColor)`), eine Lampe trifft, verschluckt wird oder `depth` 0 erreicht (schwarz).
9. Die Samples werden gemittelt (`Render`) bzw. ★ aufsummiert und durch `passes` geteilt (Vorschau). `ToBytes` zieht pro Kanal die Wurzel (Gamma), begrenzt auf 0 … 1 und rechnet auf 0 … 255 um. Dann PNG speichern bzw. ★ Textur im Fenster aktualisieren.

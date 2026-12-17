using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using Raytracer.Core;
using Raytracer.Preview;
using Raytracer.Scenes;
// Aufruf (aus dem Hauptordner Raytracer_CBM):
//   dotnet run --project Raytracer -- [szene.json] [bild.png] [--live]   ohne Szene: demo.json, mit --live: live.json
//   dotnet run --project Raytracer -- --generate-final        schreibt Raytracer/Scenes/JSON_Files/final.json
//   dotnet run --project Raytracer -- --messung               misst die Tabelle aus dem Projektplan (Tag 8)
if (args.Contains("--generate-final")) {
    FinalSceneGenerator.Write("Raytracer/Scenes/JSON_Files/final.json");
    return 0; }
if (args.Contains("--messung")) { // Messtabelle: alle Auflösungen x Tiefen x Samples
    var messung = SceneLoader.Load("Raytracer/Scenes/JSON_Files/messung.json");
    var aufwaermbild = Path.Combine(Path.GetTempPath(), "raytracer_aufwaermen.png"); // wird nicht gebraucht
    messung.Camera.ImageWidth = 400;
    messung.Camera.SamplesPerPixel = 10;
    for (int k = 1; k <= 5; k++) { // Aufwärmen, bis .NET den Code voll optimiert hat, zählt nicht mit
        var uhr = Stopwatch.StartNew();
        messung.Camera.Render(messung.World, aufwaermbild);
        Console.WriteLine($"Aufwärmen {k}: {uhr.Elapsed.TotalSeconds:F2} s"); }
    foreach (int breite in new[] { 400, 854, 1280, 1920, 2560 })
        foreach (int tiefe in new[] { 10, 50 })
            foreach (int samples in new[] { 10, 50, 100, 200 }) {
                messung.Camera.ImageWidth = breite;
                messung.Camera.MaxDepth = tiefe;
                messung.Camera.SamplesPerPixel = samples;
                var messbild = $"Raytracer/renders/messung/tag08_{breite}_{samples}samples_tiefe{tiefe}.png";
                var zeiten = new double[breite < 1000 ? 3 : 1]; // kleine Bilder 3x messen, große dauern zu lange
                for (int k = 0; k < zeiten.Length; k++) {
                    var uhr = Stopwatch.StartNew();
                    messung.Camera.Render(messung.World, messbild);
                    zeiten[k] = uhr.Elapsed.TotalSeconds; }
                Array.Sort(zeiten); // Median = mittlerer Wert
                Console.WriteLine($"| {breite} × {messung.Camera.ImageHeight} | {samples} | {tiefe} | {zeiten[zeiten.Length / 2]:F2} s |"); }
    return 0; }
// Alles, was nicht mit -- beginnt, sind Dateinamen: erst Szene, dann Bild
var dateien = args.Where(a => !a.StartsWith("--")).ToArray();
bool live = args.Contains("--live");
string szenePfad = dateien.Length > 0 ? dateien[0] // angegebene Szene hat immer Vorrang
                 : live ? "Raytracer/Scenes/JSON_Files/live.json" : "Raytracer/Scenes/JSON_Files/demo.json";
string bildPfad  = dateien.Length > 1 ? dateien[1]
                 : $"Raytracer/renders/{Path.GetFileNameWithoutExtension(szenePfad)}.png";
Scene scene;
try {
    scene = SceneLoader.Load(szenePfad); }
catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException or JsonException or InvalidDataException) {
    Console.Error.WriteLine($"Szene konnte nicht geladen werden: {e.Message}");
    return 1; }
var camera = scene.Camera;
if (live)
    LivePreview.Run(scene.World, camera, () => { // bei Taste R: Farben neu würfeln
        Umfaerben(scene.Materials.GetValueOrDefault("mitte"), ZufallsFarbe());
        Umfaerben(scene.Materials.GetValueOrDefault("rechts"), ZufallsFarbe());
        // Boden und Himmel gemeinsam würfeln, bis sich die Farbtöne klar unterscheiden
        Vector3 boden, himmel;
        do {
            boden  = ZufallsFarbe();
            himmel = HelleZufallsFarbe();
        } while (AehnlicherFarbton(boden * himmel, himmel)); // boden * himmel: so sieht der Boden im Himmelslicht aus
        Umfaerben(scene.Materials.GetValueOrDefault("boden"), boden);
        camera.SkyColor = himmel; });
else {
    var sw = Stopwatch.StartNew();
    camera.Render(scene.World, bildPfad);
    sw.Stop();
    Console.WriteLine($"{bildPfad}: {sw.Elapsed.TotalSeconds:F2} s"); }
return 0;
// Setzt die Albedo, egal welches Material es ist. Glas und Licht haben keine -> nichts tun
static void Umfaerben(IMaterial? material, Vector3 farbe) {
    switch (material) {
        case Lambertian l: l.Albedo = farbe; break;
        case Metal m:      m.Albedo = farbe; break;
        case Checker c:    c.Albedo = farbe; break; } }
// Jeder Kanal zufällig 0..1
static Vector3 ZufallsFarbe() => new(Random.Shared.NextSingle(),
                                     Random.Shared.NextSingle(),
                                     Random.Shared.NextSingle());
// Blasser Farbton für den Himmel: ein Kanal 1, einer 0.5, einer dazwischen -> nie grau oder dunkel
static Vector3 HelleZufallsFarbe() {
    float[] kanaele = [0.5f, 0.5f + 0.5f * Random.Shared.NextSingle(), 1f];
    Random.Shared.Shuffle(kanaele); // zufällig auf R, G, B verteilen
    return new Vector3(kanaele[0], kanaele[1], kanaele[2]); }
// Grauanteil abziehen -> übrig bleibt die Richtung des Farbtons. Skalarprodukt >= 0: höchstens 90° auseinander (oder grau)
static bool AehnlicherFarbton(Vector3 a, Vector3 b) {
    var tonA = a - new Vector3((a.X + a.Y + a.Z) / 3f);
    var tonB = b - new Vector3((b.X + b.Y + b.Z) / 3f);
    return Vector3.Dot(tonA, tonB) >= 0f; }

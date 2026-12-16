using System.Numerics;
namespace Raytracer.Scenes;
// Baut die Titelbild-Szene aus dem Buch (Kapitel 14) und speichert sie als JSON
public static class FinalSceneGenerator {
    public static void Write(string path) {
        var rng = new Random(42); // fester Seed: jedes Mal dieselbe Szene
        float Zufall() => MathF.Round(rng.NextSingle(), 2);            // 0..1, 2 Nachkommastellen
        float ZufallVon(float min, float max) => MathF.Round(min + (max - min) * rng.NextSingle(), 2);
        Vector3 Farbe() => new(Zufall(), Zufall(), Zufall());
        var scene = new SceneFile();
        // Kamera wie im Buch, erst klein zum Testen
        scene.Camera.AspectRatio = 16f / 9f;
        scene.Camera.ImageWidth = 400;
        scene.Camera.SamplesPerPixel = 10;
        scene.Camera.MaxDepth = 50;
        scene.Camera.Vfov = 20;
        scene.Camera.LookFrom = new(13, 2, 3);
        scene.Camera.LookAt = Vector3.Zero;
        scene.Camera.VUp = Vector3.UnitY;
        scene.Camera.DefocusAngle = 0.6f;
        scene.Camera.FocusDist = 10;
        // Boden und die drei großen Kugeln
        scene.Materials["boden"] = new() { Type = "lambertian", Albedo = new(0.5f, 0.5f, 0.5f) };
        scene.Materials["glas"]  = new() { Type = "dielectric", RefractionIndex = 1.5f };
        scene.Materials["matt"]  = new() { Type = "lambertian", Albedo = new(0.4f, 0.2f, 0.1f) };
        scene.Materials["metall"] = new() { Type = "metal", Albedo = new(0.7f, 0.6f, 0.5f), Fuzz = 0f };
        scene.Objects.Add(new() { Type = "sphere", Center = new(0, -1000, 0), Radius = 1000, Material = "boden" });
        scene.Objects.Add(new() { Type = "sphere", Center = new(0, 1, 0),  Radius = 1, Material = "glas" });
        scene.Objects.Add(new() { Type = "sphere", Center = new(-4, 1, 0), Radius = 1, Material = "matt" });
        scene.Objects.Add(new() { Type = "sphere", Center = new(4, 1, 0),  Radius = 1, Material = "metall" });
        // Raster aus kleinen Kugeln
        for (int a = -11; a < 11; a++)
            for (int b = -11; b < 11; b++) {
                var center = new Vector3(a + 0.9f * Zufall(), 0.2f, b + 0.9f * Zufall());
                if ((center - new Vector3(4, 0.2f, 0)).Length() <= 0.9f)
                    continue; // nicht in die große Metallkugel
                string name = $"k_{a}_{b}";
                float wahl = rng.NextSingle();
                if (wahl < 0.8f)        // 80 % matt
                    scene.Materials[name] = new() { Type = "lambertian", Albedo = Farbe() * Farbe() };
                else if (wahl < 0.95f)  // 15 % Metall
                    scene.Materials[name] = new() { Type = "metal",
                        Albedo = new(ZufallVon(0.5f, 1), ZufallVon(0.5f, 1), ZufallVon(0.5f, 1)), Fuzz = ZufallVon(0, 0.5f) };
                else                    // 5 % Glas, alle teilen sich "glas"
                    name = "glas";
                scene.Objects.Add(new() { Type = "sphere", Center = center, Radius = 0.2f, Material = name }); }
        SceneLoader.Save(scene, path);
        Console.WriteLine($"{path}: {scene.Objects.Count} Objekte, {scene.Materials.Count} Materialien"); } }

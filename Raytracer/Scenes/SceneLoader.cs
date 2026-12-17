using System.Text.Json;
using System.Text.Json.Serialization;
using Raytracer.Core;
namespace Raytracer.Scenes;
// Was der Loader zurückgibt: fertige Welt, fertige Kamera, Materialien zum Nachschlagen per Name
public record Scene(HittableList World, Camera Camera, Dictionary<string, IMaterial> Materials);
public static class SceneLoader {
    // Gemeinsame Einstellungen für Lesen und Schreiben
    public static readonly JsonSerializerOptions Options = new() {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,          // Vfov <-> "vfov"
        PropertyNameCaseInsensitive = true,                         // "VFov" geht beim Lesen auch
        ReadCommentHandling = JsonCommentHandling.Skip,             // // Kommentare erlaubt
        AllowTrailingCommas = true,                                 // Komma nach dem letzten Eintrag ok
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, // nicht gesetzte Felder beim Schreiben weglassen
        WriteIndented = true,
        Converters = { new Vector3JsonConverter() } };
    public static Scene Load(string path) {
        var json = File.ReadAllText(path);
        var file = JsonSerializer.Deserialize<SceneFile>(json, Options)
                   ?? throw new InvalidDataException($"{path} ist leer");
        // 1. Materialien bauen
        var materials = new Dictionary<string, IMaterial>();
        foreach (var (name, m) in file.Materials)
            materials[name] = BuildMaterial(name, m);
        // 2. Objekte bauen und über den Namen mit ihrem Material verknüpfen
        var world = new HittableList();
        for (int i = 0; i < file.Objects.Count; i++) {
            var o = file.Objects[i];
            if (!materials.TryGetValue(o.Material, out var material))
                throw new InvalidDataException($"Objekt Nr. {i}: Material \"{o.Material}\" gibt es nicht. Vorhanden: {string.Join(", ", materials.Keys)}");
            world.Add(BuildObject(i, o, material)); }
        // 3. Kamera ist schon fertig eingelesen
        return new Scene(world, file.Camera, materials); }
    private static IMaterial BuildMaterial(string name, MaterialData m) {
        string wo = $"Material \"{name}\"";
        return m.Type switch {
            "lambertian"   => new Lambertian(Pflicht(m.Albedo, wo, "albedo")),
            "metal"        => new Metal(Pflicht(m.Albedo, wo, "albedo"), m.Fuzz ?? 0f), // fuzz darf fehlen
            "dielectric"   => new Dielectric(Pflicht(m.RefractionIndex, wo, "refractionIndex")),
            "checker"      => new Checker(Pflicht(m.Albedo, wo, "albedo"), m.Feld ?? 0.5f, m.Albedo2 ?? default),
            "diffuseLight" => new DiffuseLight(Pflicht(m.Emit, wo, "emit")),
            _ => throw new InvalidDataException($"{wo}: unbekannter Typ \"{m.Type}\"") }; }
    private static IHittable BuildObject(int i, ObjectData o, IMaterial material) {
        string wo = $"Objekt Nr. {i}";
        return o.Type switch {
            "sphere" => new Sphere(Pflicht(o.Center, wo, "center"), Pflicht(o.Radius, wo, "radius"), material),
            "plane"  => new Plane(Pflicht(o.Point, wo, "point"), Pflicht(o.Normal, wo, "normal"), material),
            _ => throw new InvalidDataException($"{wo}: unbekannter Typ \"{o.Type}\"") }; }
    // Wert da? Dann zurückgeben. Sonst klare Fehlermeldung.
    private static T Pflicht<T>(T? wert, string wo, string feld) where T : struct =>
        wert ?? throw new InvalidDataException($"{wo}: \"{feld}\" fehlt");
    // Umgekehrt: SceneFile -> JSON-Datei (für den Generator)
    public static void Save(SceneFile file, string path) =>
        File.WriteAllText(path, JsonSerializer.Serialize(file, Options)); }

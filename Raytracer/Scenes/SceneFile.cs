using System.Numerics;
using Raytracer.Core;
namespace Raytracer.Scenes;
// Bildet die JSON-Datei 1:1 ab. Nur Daten, keine Logik.
public class SceneFile {
    public Camera Camera { get; set; } = new();
    public Dictionary<string, MaterialData> Materials { get; set; } = [];
    public List<ObjectData> Objects { get; set; } = []; }
// Ein Material aus der Datei. Welche Felder gebraucht werden, hängt von Type ab.
// ? = darf fehlen (null). So sieht der Loader, ob etwas vergessen wurde.
public class MaterialData {
    public string Type { get; set; } = "";     // lambertian, metal, dielectric, checker, diffuseLight
    public Vector3? Albedo { get; set; }        // lambertian, metal, checker
    public Vector3? Albedo2 { get; set; }       // checker (dunkle Felder), darf fehlen = schwarz
    public float? Fuzz { get; set; }            // metal
    public float? RefractionIndex { get; set; } // dielectric
    public float? Feld { get; set; }            // checker
    public Vector3? Emit { get; set; } }        // diffuseLight
// Ein Objekt aus der Datei
public class ObjectData {
    public string Type { get; set; } = "";     // sphere, plane
    public Vector3? Center { get; set; }        // sphere
    public float? Radius { get; set; }          // sphere
    public Vector3? Point { get; set; }         // plane
    public Vector3? Normal { get; set; }        // plane
    public string Material { get; set; } = ""; }

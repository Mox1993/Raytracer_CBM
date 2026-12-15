using System.Numerics;
namespace Raytracer.Core;
// Spiegelnde Oberfläche: Einfallswinkel = Ausfallswinkel, optional verschwommen (Fuzz).
public class Metal : IMaterial {
    public Vector3 Albedo { get; set; } // Färbung des Spiegelbilds pro Kanal (R, G, B je 0..1)
    public float Fuzz { get; }     // 0 = perfekter Spiegel, 1 = sehr matt
    public Metal(Vector3 albedo, float fuzz) {
        Albedo = albedo;
        Fuzz = fuzz < 1f ? fuzz : 1f; // höchstens 1
    }
    public bool Scatter(in Ray rayIn, in HitRecord rec,
                        out Vector3 attenuation, out Ray scattered) {
        // r = v - 2·(v·n)·n  (rec.Normal hat Länge 1)
        var reflected = Vector3.Reflect(rayIn.Direction, rec.Normal);
        // Auf Länge 1 bringen, dann zufälliger Punkt auf Kugel mit Radius Fuzz um die Spitze
        reflected = Vector3.Normalize(reflected) + Fuzz * MathUtil.RandomUnitVector();
        scattered = new Ray(rec.P, reflected);
        attenuation = Albedo;
        // Zeigt der Strahl in die Kugel hinein -> verschlucken
        return Vector3.Dot(scattered.Direction, rec.Normal) > 0f;
    }
}

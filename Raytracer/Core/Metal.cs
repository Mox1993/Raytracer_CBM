using System.Numerics;
namespace Raytracer.Core;
// Spiegelnde Oberfläche: Einfallswinkel = Ausfallswinkel.
public class Metal : IMaterial {
    public Vector3 Albedo { get; } // Färbung des Spiegelbilds pro Kanal (R, G, B je 0..1)
    public Metal(Vector3 albedo) {
        Albedo = albedo;
    }
    public bool Scatter(in Ray rayIn, in HitRecord rec,
                        out Vector3 attenuation, out Ray scattered) {
        // r = v - 2·(v·n)·n  (rec.Normal hat Länge 1)
        var reflected = Vector3.Reflect(rayIn.Direction, rec.Normal);
        scattered = new Ray(rec.P, reflected);
        attenuation = Albedo;
        return true; // wird in Schritt 4 angepasst
    }
}

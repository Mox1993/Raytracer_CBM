using System.Numerics;
namespace Raytracer.Core;
// Matte (diffuse) Oberfläche: streut in zufällige Richtung um die Normale.
public class Lambertian : IMaterial {
    public Vector3 Albedo { get; set; } // Anteil des zurückgeworfenen Lichts pro Kanal (R, G, B je 0..1)
    public Lambertian(Vector3 albedo) {
        Albedo = albedo;
    }
    public bool Scatter(in Ray rayIn, in HitRecord rec,
                        out Vector3 attenuation, out Ray scattered) {
        var direction = rec.Normal + MathUtil.RandomUnitVector();
        // Sonderfall: Zufallsvektor fast genau -Normal -> Richtung fast Nullvektor
        if (MathUtil.NearZero(direction))
            direction = rec.Normal;
        scattered = new Ray(rec.P, direction);
        attenuation = Albedo;
        return true; // matte Flächen schlucken nie ganz
    }
}

using System.Numerics;
namespace Raytracer.Core;
// Matte Oberfläche mit Schachbrettmuster in der x-z-Ebene.
public class Checker : IMaterial
{
    public Vector3 Albedo { get; set; }
    public float Feld { get; }

    public Checker(Vector3 albedo, float feld)
    {
        Albedo = albedo;
        Feld = feld;
    }
    public bool Scatter(in Ray rayIn, in HitRecord rec,
        out Vector3 attenuation, out Ray scattered)
    {
        // Streuung wie bei Lambertian
        var direction = rec.Normal + MathUtil.RandomUnitVector();
        if (MathUtil.NearZero(direction))
            direction = rec.Normal;
        scattered = new Ray(rec.P, direction);
        // In welchem Feld liegt der Treffer?
        int kx = (int)MathF.Floor(rec.P.X / Feld);
        int kz = (int)MathF.Floor(rec.P.Z / Feld);
        bool gerade = ((kx + kz) & 1) == 0;
        attenuation = gerade ? Albedo : Vector3.Zero; // ungerade = schwarz
        return true;
    }
}

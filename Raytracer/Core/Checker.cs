using System.Numerics;
namespace Raytracer.Core;
// Matte Oberfläche mit Schachbrettmuster in der x-z-Ebene.
public class Checker : IMaterial
{
    public Vector3 Albedo { get; set; }  // helle Felder
    public Vector3 Albedo2 { get; set; } // dunkle Felder
    public float Feld { get; }

    public Checker(Vector3 albedo, float feld, Vector3 albedo2 = default) // default = schwarz
    {
        Albedo = albedo;
        Feld = feld;
        Albedo2 = albedo2;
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
        attenuation = gerade ? Albedo : Albedo2;
        return true;
    }
}

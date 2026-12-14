using System.Numerics;
namespace Raytracer.Core;
// Durchsichtiges Material (Glas, Wasser): der Strahl wird an der Oberfläche gebrochen.
public class Dielectric : IMaterial
{
    public float RefractionIndex { get; } // Brechungsindex η, z. B. Glas ≈ 1.5

    public Dielectric(float refractionIndex)
    {
        RefractionIndex = refractionIndex;
    }

    public bool Scatter(in Ray rayIn, in HitRecord rec,
        out Vector3 attenuation, out Ray scattered)
    {
        attenuation = Vector3.One;
        float ri = rec.FrontFace ? 1f / RefractionIndex : RefractionIndex;
        var unit = Vector3.Normalize(rayIn.Direction);
        scattered = new Ray(rec.P, MathUtil.Refract(unit, rec.Normal, ri));
        return true;
    }
}

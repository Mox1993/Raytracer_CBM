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

        float cosTheta = MathF.Min(Vector3.Dot(-unit, rec.Normal), 1f);
        float sinTheta = MathF.Sqrt(1f - cosTheta * cosTheta); // sin² + cos² = 1
        // Snellius: sin θ′ = ri · sin θ. Über 1 gibt es keine Lösung -> Totalreflexion
        bool cannotRefract = ri * sinTheta > 1f;

        // Totalreflexion, oder per Zufall mit Wahrscheinlichkeit R spiegeln (Schlick)
        bool reflect = cannotRefract || Reflectance(cosTheta, ri) > Random.Shared.NextSingle();

        Vector3 direction = reflect
            ? Vector3.Reflect(unit, rec.Normal)
            : MathUtil.Refract(unit, rec.Normal, ri);

        scattered = new Ray(rec.P, direction);
        return true;
    }

    // Schlick-Näherung: Anteil, der gespiegelt wird. R = R₀ + (1 − R₀) · (1 − cos θ)⁵
    private static float Reflectance(float cosine, float ri)
    {
        float r0 = (1f - ri) / (1f + ri);
        r0 = r0 * r0; // R₀ = ((1 − ri) / (1 + ri))², für Glas 0.04
        return r0 + (1f - r0) * MathF.Pow(1f - cosine, 5f);
    }
}

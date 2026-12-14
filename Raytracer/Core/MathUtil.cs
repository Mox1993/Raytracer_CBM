using System.Numerics;
namespace Raytracer.Core;
public static class MathUtil {
    // Zufallszahl von -1 bis +1
    private static float RandomMinusOneToOne() => Random.Shared.NextSingle() * 2f - 1f;
    // Zufällige Richtung (Länge 1), gleichmäßig über alle Richtungen verteilt
    public static Vector3 RandomUnitVector() {
        while (true) {
            var p = new Vector3(RandomMinusOneToOne(), RandomMinusOneToOne(), RandomMinusOneToOne());
            float lenSq = p.LengthSquared();
            // Nur Punkte innerhalb der Kugel behalten, aber nicht zu nah an der Mitte
            if (lenSq > 1e-30f && lenSq <= 1f) {
                return p / MathF.Sqrt(lenSq); } } }
    // true, wenn der Vektor in allen drei Komponenten fast 0 ist
    public static bool NearZero(Vector3 v) {
        const float eps = 1e-8f;
        return MathF.Abs(v.X) < eps && MathF.Abs(v.Y) < eps && MathF.Abs(v.Z) < eps; } }

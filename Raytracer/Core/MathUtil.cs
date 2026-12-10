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
                return p / MathF.Sqrt(lenSq); } } } }

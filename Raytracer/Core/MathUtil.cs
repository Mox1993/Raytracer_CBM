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
    // Zufälliger Punkt in der Einheitsscheibe (z = 0), nicht normalisiert
    public static Vector3 RandomInUnitDisk() {
        while (true) {
            var p = new Vector3(RandomMinusOneToOne(), RandomMinusOneToOne(), 0f);
            if (p.LengthSquared() < 1f)
                return p; } }
    // true, wenn der Vektor in allen drei Komponenten fast 0 ist
    public static bool NearZero(Vector3 v) {
        const float eps = 1e-8f;
        return MathF.Abs(v.X) < eps && MathF.Abs(v.Y) < eps && MathF.Abs(v.Z) < eps; }
    // Brechung nach Snellius. uv: Strahlrichtung (Länge 1), n: Normale (Länge 1), ratio = η / η′
    public static Vector3 Refract(Vector3 uv, Vector3 n, float ratio) {
        float cosTheta = MathF.Min(Vector3.Dot(-uv, n), 1f);   // Min fängt Rundungsfehler ab
        Vector3 rOutPerp = ratio * (uv + cosTheta * n);        // Anteil entlang der Fläche
        Vector3 rOutParallel = -MathF.Sqrt(MathF.Abs(1f - rOutPerp.LengthSquared())) * n; // Rest, Länge 1
        return rOutPerp + rOutParallel; } }

using System.Numerics;
namespace Raytracer.Core;
// Ein Material entscheidet, was mit dem Strahl am Trefferpunkt passiert.
// attenuation: wie viel Licht pro Farbkanal übrig bleibt (R, G, B je 0..1)
// scattered:   der neue Strahl, der weiterfliegt
// Rückgabe false = Licht wird verschluckt.
public interface IMaterial {
    bool Scatter(in Ray rayIn, in HitRecord rec,
                 out Vector3 attenuation, out Ray scattered);
}

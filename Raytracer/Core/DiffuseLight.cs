using System.Numerics;
namespace Raytracer.Core;
// Lampe: leuchtet selbst und streut nichts.
public class DiffuseLight : IMaterial {
    public Vector3 Emit { get; set; } // abgegebenes Licht pro Kanal (R, G, B), darf über 1 liegen
    public DiffuseLight(Vector3 emit) {
        Emit = emit;
    }
    public bool Scatter(in Ray rayIn, in HitRecord rec,
                        out Vector3 attenuation, out Ray scattered) {
        attenuation = default; // out-Parameter müssen gesetzt werden
        scattered = default;
        return false; // Ende des Pfads, der Strahl fliegt nicht weiter
    }
    public Vector3 Emitted(in HitRecord rec) => Emit;
}

using System.Numerics;
namespace Raytracer.Core;

// Der "Zettel", den ein Objekt bei einem Treffer ausfüllt.
// Nicht readonly, weil das getroffene Objekt die Felder nacheinander befüllt.
public struct HitRecord {
    public float T;           // wie weit entlang des Strahls
    public Vector3 P;         // Trefferpunkt = ray.At(T)
    public Vector3 Normal;    // Normale am Trefferpunkt, Länge 1
    public bool FrontFace;    // kommt in Schritt 3
}

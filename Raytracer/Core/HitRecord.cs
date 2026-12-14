using System.Numerics;
namespace Raytracer.Core;
// Der "Zettel", den ein Objekt bei einem Treffer ausfüllt.
public struct HitRecord {
    public float T;           // wie weit entlang des Strahls
    public Vector3 P;         // Trefferpunkt = ray.At(T)
    public Vector3 Normal;    // Normale
    public bool FrontFace;    // true = Strahl kam von außen
    public IMaterial Material; // Material der getroffenen Kugel
    // outwardNormal muss Länge 1 haben und nach außen zeigen.
    public void SetFaceNormal(in Ray ray, Vector3 outwardNormal) {
        // Dot < 0 == Treffer von außen
        FrontFace = Vector3.Dot(ray.Direction, outwardNormal) < 0f;
        if (FrontFace){
            Normal = outwardNormal;
        }
        else{
            Normal = -outwardNormal;
        } } }

using System.Numerics;
namespace Raytracer.Core;
// Unendlich große Ebene durch einen Punkt, senkrecht zur Normalen.
public class Plane : IHittable {
    public Vector3 Point { get; }  // beliebiger Punkt auf der Ebene
    public Vector3 Normal { get; } // Länge 1
    public IMaterial Material { get; }
    public Plane(Vector3 point, Vector3 normal, IMaterial material) {
        Point = point;
        Normal = Vector3.Normalize(normal);
        Material = material; }
    public bool Hit(in Ray ray, Interval rayT, out HitRecord rec) {
        rec = default;
        float denom = Vector3.Dot(ray.Direction, Normal);
        if (MathF.Abs(denom) < 1e-8f)
            return false;
        float t = Vector3.Dot(Point - ray.Origin, Normal) / denom;
        if (!rayT.Surrounds(t))
            return false;
        rec.T = t;
        rec.P = ray.At(t);
        rec.SetFaceNormal(ray, Normal);
        rec.Material = Material;
        return true; } }

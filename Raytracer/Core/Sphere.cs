using System.Numerics;
namespace Raytracer.Core;
public class Sphere : IHittable {
    public Vector3 Center { get; }
    public float Radius { get; }

    public Sphere(Vector3 center, float radius) {
        Center = center;
        Radius = radius;
    }
    public bool Hit(in Ray ray, float tMin, float tMax, out HitRecord rec) {
        rec = default;
        Vector3 oc = Center - ray.Origin;
        float a = ray.Direction.LengthSquared();        // D·D
        float h = Vector3.Dot(ray.Direction, oc);       // D·oc
        float c = oc.LengthSquared() - Radius * Radius; // oc·oc − r²
        float discriminant = h * h - a * c;
        if (discriminant < 0f)
            return false;
        float sqrtd = MathF.Sqrt(discriminant);
        // Erst vorne - Dann hinten
        float root = (h - sqrtd) / a;
        if (root <= tMin || root >= tMax) {
            root = (h + sqrtd) / a;
            if (root <= tMin || root >= tMax)
                return false;
        }
        rec.T = root;
        rec.P = ray.At(root);
        rec.Normal = (rec.P - Center) / Radius; // Länge 1, weil |P − Center| = Radius
        return true;
    }
}

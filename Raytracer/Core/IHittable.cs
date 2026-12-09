namespace Raytracer.Core;

// Alles, was ein Strahl treffen kann.
public interface IHittable {
    // true, wenn ein Treffer mit tMin < t < tMax existiert; rec ist dann ausgefüllt.
    bool Hit(in Ray ray, float tMin, float tMax, out HitRecord rec);
}

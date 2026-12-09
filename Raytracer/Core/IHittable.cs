namespace Raytracer.Core;

// Alles, was ein Strahl treffen kann.
public interface IHittable {
    // true, wenn ein Treffer mit rayT.Min < t < rayT.Max existiert; rec ist dann ausgefüllt.
    bool Hit(in Ray ray, Interval rayT, out HitRecord rec);
}

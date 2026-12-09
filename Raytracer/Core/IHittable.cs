namespace Raytracer.Core;
// Alles, was ein Strahl treffen kann.
public interface IHittable {
    // Treffer mit rayT.Min < t < rayT.Max -> TRUE
    bool Hit(in Ray ray, Interval rayT, out HitRecord rec);
}

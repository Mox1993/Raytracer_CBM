namespace Raytracer.Core;

// Eine Sammlung von Objekten, die sich selbst wie ein Objekt verhält.
public class HittableList : IHittable {
    private readonly List<IHittable> _objects = new();

    public void Add(IHittable obj) => _objects.Add(obj);

    public bool Hit(in Ray ray, Interval rayT, out HitRecord rec) {
        rec = default;
        bool hitAnything = false;
        float closestSoFar = rayT.Max;

        foreach (var obj in _objects) {
            // Nur Treffer zählen, die näher sind als der bisher nächste
            if (obj.Hit(ray, new Interval(rayT.Min, closestSoFar), out var temp)) {
                hitAnything = true;
                closestSoFar = temp.T;
                rec = temp;
            }
        }
        return hitAnything;
    }
}

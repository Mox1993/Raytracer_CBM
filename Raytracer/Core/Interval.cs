namespace Raytracer.Core;
public readonly struct Interval {
    public readonly float Min;
    public readonly float Max;
    public Interval(float min, float max) {
        Min = min;
        Max = max;
    }
    public bool Surrounds(float x) => Min < x && x < Max;
    public bool Contains(float x) => Min <= x && x <= Max;
    // x auf [Min, Max] begrenzen
    public float Clamp(float x) => Math.Clamp(x, Min, Max);
}

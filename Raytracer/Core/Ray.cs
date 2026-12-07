using System.Numerics;
namespace Raytracer.Core;
public readonly struct Ray {
    public Vector3 Origin { get; }
    public Vector3 Direction { get; }

     public Ray(Vector3 origin, Vector3 direction) {
        Origin = origin;
        Direction = direction;
    }
    // P(t) = Origin + t * Direction
    public Vector3 At(float t) => Origin + t * Direction;
}
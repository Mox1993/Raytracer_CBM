using System.Numerics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
namespace Raytracer.Core;
public class Camera {
    // Einstellungen
    public float AspectRatio { get; set; } = 16f / 9f; //Breite / Höhe
    public int ImageWidth { get; set; } = 400;          //Breite in Pixeln
    // Daraus berechnet
    private int _imageHeight;
    private Vector3 _center;      // Kameraposition
    private Vector3 _pixel00Loc;  // Mitte von Pixel (0,0)
    private Vector3 _pixelDeltaU; // Schritt ein Pixel nach rechts
    private Vector3 _pixelDeltaV; // Schritt ein Pixel nach unten
    public void Render(IHittable world, string path) {
        Initialize();
        using var image = new Image<Rgb24>(ImageWidth, _imageHeight);
        for (int j = 0; j < _imageHeight; j++) {
            for (int i = 0; i < ImageWidth; i++) {
                var pixelCenter = _pixel00Loc + i * _pixelDeltaU + j * _pixelDeltaV;
                var ray = new Ray(_center, pixelCenter - _center);
                Vector3 color = RayColor(ray, world);
                int ir = (int)(255.999f * color.X);
                int ig = (int)(255.999f * color.Y);
                int ib = (int)(255.999f * color.Z);
                image[i, j] = new Rgb24((byte)ir, (byte)ig, (byte)ib);
            }
        }
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        image.SaveAsPng(path);
    }
    private void Initialize() {
        _imageHeight = Math.Max(1, (int)(ImageWidth / AspectRatio));
        _center = Vector3.Zero;

        // Viewport: Höhe fest, Breite aus dem tatsächlichen Seitenverhältnis (Höhe ist gerundet)
        const float focalLength = 1f; // Abstand Kamera <-> Viewport
        const float viewportHeight = 2f;
        float viewportWidth = viewportHeight * ImageWidth / _imageHeight;

        // Vektoren entlang der Viewport-Kanten: U nach rechts, V nach unten (Bildzeile j wächst nach unten)
        var viewportU = new Vector3(viewportWidth, 0f, 0f);
        var viewportV = new Vector3(0f, -viewportHeight, 0f);

        // Schrittweite von Pixel zu Pixel
        _pixelDeltaU = viewportU / ImageWidth;
        _pixelDeltaV = viewportV / _imageHeight;

        // Obere linke Ecke des Viewports und Mitte des ersten Pixels
        var viewportUpperLeft = _center
                                - new Vector3(0f, 0f, focalLength)
                                - viewportU / 2f
                                - viewportV / 2f;
        _pixel00Loc = viewportUpperLeft + 0.5f * (_pixelDeltaU + _pixelDeltaV);
    }

    private static Vector3 RayColor(in Ray ray, IHittable world) {
        if (world.Hit(ray, new Interval(0f, float.PositiveInfinity), out var rec))
            return 0.5f * (rec.Normal + Vector3.One);

        // Himmelsverlauf
        var unit = Vector3.Normalize(ray.Direction);
        float a = 0.5f * (unit.Y + 1f); // y ∈ [-1, 1] -> [0, 1]
        return Vector3.Lerp(Vector3.One, new Vector3(0.5f, 0.7f, 1.0f), a);
    }
}

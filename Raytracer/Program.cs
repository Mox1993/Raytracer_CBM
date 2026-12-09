using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Numerics;
using Raytracer.Core;

// Bild
const int width = 400;
const float aspectRatio = 16f / 9f;
int height = Math.Max(1, (int)(width / aspectRatio));
// Kamera
const float focalLength = 1f; // Abstand Kamera<–>Viewport
var cameraCenter = Vector3.Zero;
// Viewport: Höhe fest, Breite aus dem tatsächlichen Seitenverhältnis (height ist gerundet)
const float viewportHeight = 2f;
float viewportWidth = viewportHeight * width / height;
// Vektoren entlang der Viewport-Kanten: U nach rechts, V nach unten (Bildzeile j wächst nach unten)
var viewportU = new Vector3(viewportWidth, 0f, 0f);
var viewportV = new Vector3(0f, -viewportHeight, 0f);
// Schrittweite von Pixel zu Pixel
var pixelDeltaU = viewportU / width;
var pixelDeltaV = viewportV / height;
// Obere linke Ecke des Viewports und Mitte des ersten Pixels
var viewportUpperLeft = cameraCenter
                        - new Vector3(0f, 0f, focalLength)
                        - viewportU / 2f
                        - viewportV / 2f;
var pixel00Loc = viewportUpperLeft + 0.5f * (pixelDeltaU + pixelDeltaV);
// Welt
var world = new HittableList();
world.Add(new Sphere(new Vector3(0f, 0f, -1f), 0.5f));      // kleine Kugel
world.Add(new Sphere(new Vector3(0f, -100.5f, -1f), 100f)); // Boden: Oberseite bei y = -0.5
using var image = new Image<Rgb24>(width, height);
using (var writer = new StreamWriter("bild.ppm"))
{
    writer.WriteLine("P3");
    writer.WriteLine($"{width} {height}");
    writer.WriteLine("255");
    for (int j = 0; j < height; j++)
    {
        for (int i = 0; i < width; i++)
        {
            var pixelCenter = pixel00Loc + i * pixelDeltaU + j * pixelDeltaV;
            var direction = pixelCenter - cameraCenter;
            var ray = new Ray(cameraCenter, direction);
            Vector3 color = RayColor(ray, world);
            int ir = (int)(255.999f * color.X);
            int ig = (int)(255.999f * color.Y);
            int ib = (int)(255.999f * color.Z);
            writer.WriteLine($"{ir} {ig} {ib}");
            image[i, j] = new Rgb24((byte)ir, (byte)ig, (byte)ib);
        }
    }
}

Directory.CreateDirectory("Raytracer/renders");
image.SaveAsPng("Raytracer/renders/tag03_welt.png");

static Vector3 RayColor(in Ray ray, IHittable world)
{
    if (world.Hit(ray, new Interval(0f, float.PositiveInfinity), out var rec))
        return 0.5f * (rec.Normal + Vector3.One);

    //Himmelsverlauf
    var unit = Vector3.Normalize(ray.Direction);
    float a = 0.5f * (unit.Y + 1f); // y ∈ [-1, 1] -> [0, 1]
    return Vector3.Lerp(Vector3.One, new Vector3(0.5f, 0.7f, 1.0f), a);
}
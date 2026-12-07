using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Numerics;
using Raytracer.Core;

// Bild (16:9)
const int width = 400;
const int height = 225;
// Viewport
const float viewportHeight = 2f;
const float viewportWidth = viewportHeight * width / (float)height;

using var image = new Image<Rgb24>(width, height);
using (var writer = new StreamWriter("bild.ppm")){
    writer.WriteLine("P3");
    writer.WriteLine($"{width} {height}");
    writer.WriteLine("255");

    for (int j = 0; j < height; j++){
        for (int i = 0; i < width; i++){
            float u = i / (float)(width - 1);   // 0..1 nach rechts
            float v = j / (float)(height - 1);  // 0..1 nach unten

            // Y-Achse gedreht
            var direction = new Vector3((u - 0.5f) * viewportWidth, (0.5f - v) * viewportHeight, -1f);
            var ray = new Ray(Vector3.Zero, direction);

            Vector3 color = RayColor(ray);
            int ir = (int)(255.999f * color.X);
            int ig = (int)(255.999f * color.Y);
            int ib = (int)(255.999f * color.Z);
            writer.WriteLine($"{ir} {ig} {ib}");
            image[i, j] = new Rgb24((byte)ir, (byte)ig, (byte)ib);
        } } }
Directory.CreateDirectory("Raytracer/renders");
image.SaveAsPng("Raytracer/renders/tag01_himmel.png");
//Himmel
static Vector3 RayColor(Ray ray) {
    var unit = Vector3.Normalize(ray.Direction);
    float a = 0.5f * (unit.Y + 1f); // y ∈ [-1, 1] -> [0, 1]
    return Vector3.Lerp(Vector3.One, new Vector3(0.5f, 0.7f, 1.0f), a);
}

using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using System.Numerics;
using Raytracer.Core;
const int width = 256;
const int height = 256;

using var image = new Image<Rgb24>(width, height);
using (var writer = new StreamWriter("bild.ppm")){
    writer.WriteLine("P3");
    writer.WriteLine($"{width} {height}");
    writer.WriteLine("255");

    for (int j = 0; j < height; j++){
        for (int i = 0; i < width; i++){
            float r = i / (float)(width - 1);
            float g = j / (float)(height - 1);
            float b = 0f;
            int ir = (int)(255.999f * r);
            int ig = (int)(255.999f * g);
            int ib = (int)(255.999f * b);
            writer.WriteLine($"{ir} {ig} {ib}");
            image[i, j] = new Rgb24((byte)ir, (byte)ig, (byte)ib);
        } } }
Directory.CreateDirectory("Raytracer/renders");
image.SaveAsPng("Raytracer/renders/test_verlauf.png");

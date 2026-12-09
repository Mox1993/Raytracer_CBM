using System.Numerics;
using Raytracer.Core;

// Welt
var world = new HittableList();
world.Add(new Sphere(new Vector3(0f, 0f, -1f), 0.5f));      // kleine Kugel
world.Add(new Sphere(new Vector3(0f, -100.5f, -1f), 100f)); // Boden: Oberseite bei y = -0.5

// Kamera
var camera = new Camera {
    AspectRatio = 16f / 9f,
    ImageWidth = 400,
};
camera.Render(world, "Raytracer/renders/tag03_antialiasing.png");

using System.Numerics;
using Raytracer.Core;
var world = new HittableList();
world.Add(new Sphere(new Vector3(0f, 0f, -1f), 0.5f));      // kl. Kugel
world.Add(new Sphere(new Vector3(0f, -100.5f, -1f), 100f)); // Boden
var camera = new Camera {
    AspectRatio = 16f / 9f,
    ImageWidth = 400,
    MaxDepth = 50, };
camera.Render(world, "Raytracer/renders/tag04_d_himmel_rot.png");

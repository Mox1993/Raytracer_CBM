using System.Numerics;
using Raytracer.Core;
var world = new HittableList();
var materialGround = new Lambertian(new Vector3(0.8f, 0.8f, 0f));   // Gelb
var materialCenter = new Lambertian(new Vector3(0.1f, 0.2f, 0.5f)); // Blau
var materialLeft   = new Dielectric(1.00f / 1.33f);                  // Test: Luftblase in Wasser (Glas wäre 1.5f)
var materialRight  = new Metal(new Vector3(0.8f, 0.6f, 0.2f), 1.0f); // Gold, sehr matt
world.Add(new Sphere(new Vector3(0f, -100.5f, -1f), 100f, materialGround)); // Boden
world.Add(new Sphere(new Vector3(0f, 0f, -1.2f), 0.5f, materialCenter));    // Mitte
world.Add(new Sphere(new Vector3(-1f, 0f, -1f), 0.5f, materialLeft));       // links
world.Add(new Sphere(new Vector3(1f, 0f, -1f), 0.5f, materialRight));       // rechts
var camera = new Camera {
    AspectRatio = 16f / 9f,
    ImageWidth = 400,
    MaxDepth = 50, };
camera.Render(world, "Raytracer/renders/tag06_b_totalreflexion.png");

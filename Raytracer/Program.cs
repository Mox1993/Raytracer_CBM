using System.Numerics;
using Raytracer.Core;
using Raytracer.Preview;
var world = new HittableList();
var materialGround = new Checker(new Vector3(0.8f, 0.8f, 0f), 0.5f); // Gelb/Schwarz
var materialCenter = new Lambertian(new Vector3(0.1f, 0.2f, 0.5f)); // Blau
var materialLeft   = new Dielectric(1.5f);                           // Glas
var materialBubble = new Dielectric(1.00f / 1.50f);                  // Luft in Glas
var materialRight  = new Metal(new Vector3(0.8f, 0.6f, 0.2f), 1.0f); // Gold, sehr matt
world.Add(new Sphere(new Vector3(0f, -100.5f, -1f), 100f, materialGround)); // Boden
world.Add(new Sphere(new Vector3(0f, 0f, -1.2f), 0.5f, materialCenter));    // Mitte
world.Add(new Sphere(new Vector3(-1f, 0f, -1f), 0.5f, materialLeft));       // links, Glas außen
world.Add(new Sphere(new Vector3(-1f, 0f, -1f), 0.4f, materialBubble));     // links, Luftblase innen
world.Add(new Sphere(new Vector3(1f, 0f, -1f), 0.5f, materialRight));       // rechts
var camera = new Camera {
    AspectRatio = 16f / 9f,
    ImageWidth = 400,
    MaxDepth = 50,
    Vfov = 20,
    LookFrom = new(-2f, 2f, 1f),
    LookAt = new(0f, 0f, -1f),
    DefocusAngle = 10f,
    FocusDist = 3.4f, };
if (args.Contains("--live"))
    LivePreview.Run(world, camera, () => { // bei Taste R: Farben neu würfeln
        materialCenter.Albedo = ZufallsFarbe();
        materialRight.Albedo  = ZufallsFarbe();
        // Boden und Himmel gemeinsam würfeln, bis sich die Farbtöne klar unterscheiden
        Vector3 boden, himmel;
        do {
            boden  = ZufallsFarbe();
            himmel = HelleZufallsFarbe();
        } while (AehnlicherFarbton(boden * himmel, himmel)); // boden * himmel: so sieht der Boden im Himmelslicht aus
        materialGround.Albedo = boden;
        camera.SkyColor       = himmel; });
else
    camera.Render(world, "Raytracer/renders/tag07_b_unschaerfe.png");
// Jeder Kanal zufällig 0..1
static Vector3 ZufallsFarbe() => new(Random.Shared.NextSingle(),
                                     Random.Shared.NextSingle(),
                                     Random.Shared.NextSingle());
// Blasser Farbton für den Himmel: ein Kanal 1, einer 0.5, einer dazwischen -> nie grau oder dunkel
static Vector3 HelleZufallsFarbe() {
    float[] kanaele = [0.5f, 0.5f + 0.5f * Random.Shared.NextSingle(), 1f];
    Random.Shared.Shuffle(kanaele); // zufällig auf R, G, B verteilen
    return new Vector3(kanaele[0], kanaele[1], kanaele[2]); }
// Grauanteil abziehen -> übrig bleibt die Richtung des Farbtons. Skalarprodukt >= 0: höchstens 90° auseinander (oder grau)
static bool AehnlicherFarbton(Vector3 a, Vector3 b) {
    var tonA = a - new Vector3((a.X + a.Y + a.Z) / 3f);
    var tonB = b - new Vector3((b.X + b.Y + b.Z) / 3f);
    return Vector3.Dot(tonA, tonB) >= 0f; }

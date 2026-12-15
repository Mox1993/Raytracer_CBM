using Raylib_cs;
using Raytracer.Core;
namespace Raytracer.Preview;
public static class LivePreview {
    public static void Run(IHittable world, Camera camera) {
        Raylib.InitWindow(960, 540, "Raytracer – Live-Vorschau");
        while (!Raylib.WindowShouldClose()) { // X oder Esc
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            // Schritt 4: hier kommt das Bild hin
            Raylib.EndDrawing(); }
        Raylib.CloseWindow(); } }

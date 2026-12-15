using System.Numerics;
using Raylib_cs;
using Raytracer.Core;
namespace Raytracer.Preview;
public static class LivePreview {
    public static void Run(IHittable world, Camera camera) {
        // Vorschau-Kamera: klein und schnell
        camera.ImageWidth = 1280;
        camera.SamplesPerPixel = 100;
        camera.MaxDepth = 50;
        camera.DefocusAngle = 0f;  // alles scharf
        camera.Initialize();       // muss vor ImageHeight kommen
        int w = camera.ImageWidth, h = camera.ImageHeight;
        var accum = new Vector3[w * h]; // Summe aller Durchgänge (linear)
        var pixels = new Color[w * h];  // fertige Bytes fürs Fenster
        int passes = 0;
        const int maxPasses = 100;
        int fensterB = 1280, fensterH = 720;
        Raylib.InitWindow(fensterB, fensterH, "Raytracer – Live-Vorschau");
        Raylib.SetTargetFPS(60);
        // Textur = Bild auf der Grafikkarte, geht erst bei offenem Fenster
        var img = Raylib.GenImageColor(w, h, Color.Black);
        var texture = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img); // RAM-Kopie wird nicht mehr gebraucht
        Raylib.SetTextureFilter(texture, TextureFilter.Point); // kantige Pixel statt verwaschen
        while (!Raylib.WindowShouldClose()) { // Esc
            // Ein Durchgang mehr, dann Durchschnitt (Summe / Anzahl) auf die Grafikkarte
            if (passes < maxPasses) {
                camera.RenderPass(world, accum);
                passes++;
                for (int k = 0; k < accum.Length; k++) {
                    var (r, g, b) = Camera.ToBytes(accum[k] / passes);
                    pixels[k] = new Color(r, g, b, (byte)255); }
                Raylib.UpdateTexture(texture, pixels); }
            Raylib.BeginDrawing();

            Raylib.ClearBackground(Color.Black);
            var quelle = new Rectangle(0, 0, w, h);     // ganze Textur
            var ziel = new Rectangle(0, 0, fensterB, fensterH);   // ganzes Fenster
            Raylib.DrawTexturePro(texture, quelle, ziel, Vector2.Zero, 0f, Color.White);
            Raylib.DrawText($"Samples: {passes}", 10, 10, 20, Color.White);
            Raylib.DrawFPS(10, 40);
            Raylib.EndDrawing(); }
        Raylib.UnloadTexture(texture);
        Raylib.CloseWindow(); } }

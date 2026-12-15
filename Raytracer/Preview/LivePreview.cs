using System.Numerics;
using Raylib_cs;
using Raytracer.Core;
namespace Raytracer.Preview;
public static class LivePreview {
    public static void Run(IHittable world, Camera camera, Action beiR) {
        //Vorschau-Kamera
        camera.ImageWidth = 1920;
        camera.SamplesPerPixel = 100;
        camera.MaxDepth = 50;
        camera.DefocusAngle = 0f;
        camera.Initialize();
        int w = camera.ImageWidth, h = camera.ImageHeight;
        var accum = new Vector3[w * h]; // Summe aller Durchgänge
        var pixels = new Color[w * h];  // fertige Bytes -> Fenster
        int passes = 0;
        const int maxPasses = 100;
        int fensterB = 1920, fensterH = 1080;
        Raylib.InitWindow(fensterB, fensterH, "Raytracer – Live-Vorschau");
        Raylib.SetTargetFPS(60);
        // Textur = Bild auf GK
        var img = Raylib.GenImageColor(w, h, Color.Black);
        var texture = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img); // RAM-Kopie wird nicht mehr gebraucht
        while (!Raylib.WindowShouldClose()) { // Esc
            // Wie "krass" ist die Bewegung
            float dt = Raylib.GetFrameTime();     // Sekunden seit dem letzten Frame
            float schritt = 10f * dt;            // [x] Einheit pro Sekunde
            float winkel  = MathF.PI / 3f * dt;   // [x°] pro Sekunde
            // Richtungen der Kamera
            var blick = camera.LookAt - camera.LookFrom;
            float abstand = blick.Length();       // LookAt nach Drehen gleich
            var forward = Vector3.Normalize(blick);
            var right = Vector3.Normalize(Vector3.Cross(forward, camera.VUp));
            bool bewegt = false;
            // WASD: beide Punkte verschieben -> Kamera läuft, Blickrichtung bleibt
            var weg = Vector3.Zero;
            if (Raylib.IsKeyDown(KeyboardKey.W)) weg += forward;
            if (Raylib.IsKeyDown(KeyboardKey.S)) weg -= forward;
            if (Raylib.IsKeyDown(KeyboardKey.D)) weg += right;
            if (Raylib.IsKeyDown(KeyboardKey.A)) weg -= right;
            if (weg != Vector3.Zero) {
                camera.LookFrom += schritt * weg;
                camera.LookAt += schritt * weg;
                bewegt = true; }
            // Pfeiltasten: nur den Blick drehen
            if (Raylib.IsKeyDown(KeyboardKey.Left)) { forward = Vector3.Transform(forward, Quaternion.CreateFromAxisAngle(camera.VUp, winkel)); bewegt = true; }
            if (Raylib.IsKeyDown(KeyboardKey.Right)) { forward = Vector3.Transform(forward, Quaternion.CreateFromAxisAngle(camera.VUp, -winkel)); bewegt = true; }
            if (Raylib.IsKeyDown(KeyboardKey.Up)) { forward = Vector3.Transform(forward, Quaternion.CreateFromAxisAngle(right, winkel)); bewegt = true; }
            if (Raylib.IsKeyDown(KeyboardKey.Down)) { forward = Vector3.Transform(forward, Quaternion.CreateFromAxisAngle(right, -winkel)); bewegt = true; }
            camera.LookAt = camera.LookFrom + abstand * forward;
            // Kamera geändert -> Bild von vorne aufbauen
            if (bewegt) {
                camera.Initialize();  // u, v, w, pixel00Loc neu
                Array.Clear(accum);   // alte Summen weg
                passes = 0; }
            if (Raylib.IsKeyPressed(KeyboardKey.R)) {
                beiR();
                Array.Clear(accum);   // Summen mit den alten Farben weg
                passes = 0; }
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

using System.Numerics;
using Raylib_cs;
using Raytracer.Core;
namespace Raytracer.Preview;
public static class LivePreview {
    public static void Run(IHittable world, Camera camera, Action beiR, Action<float> beiHelligkeit) {
        camera.Initialize(); // Auflösung, Tiefe, Samples und Unschärfe kommen aus der JSON
        int w = camera.ImageWidth, h = camera.ImageHeight;
        var accum = new Vector3[w * h]; // Summe aller Durchgänge
        var pixels = new Color[w * h];  // fertige Bytes -> Fenster
        int passes = 0;
        float helligkeit = 1f;          // der Lampen, 1 = wie in der JSON
        Raylib.InitWindow(w, h, "Raytracer – Live-Vorschau");
        int monitor = Raylib.GetCurrentMonitor();
        if (w > Raylib.GetMonitorWidth(monitor) || h > Raylib.GetMonitorHeight(monitor))
            Raylib.SetWindowPosition(0, 30); // größer als der Bildschirm: raylib setzt es sonst weit daneben. 30 = Platz für die Titelleiste
        Raylib.SetTargetFPS(60);
        // Textur = Bild auf GK
        var img = Raylib.GenImageColor(w, h, Color.Black);
        var texture = Raylib.LoadTextureFromImage(img);
        Raylib.UnloadImage(img); // RAM-Kopie wird nicht mehr gebraucht
        while (!Raylib.WindowShouldClose()) { // Esc
            // Wie "krass" ist die Bewegung
            float dt = Raylib.GetFrameTime();     // Sekunden seit dem letzten Frame
            float schritt = 2f * dt;            // [x] Einheit pro Sekunde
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
            // + / -: Lampen heller / dunkler, *: Blickwinkel umschalten. Zeichen statt Tasten abfragen, KeyboardKey kennt nur das US-Layout
            float neu = helligkeit;
            for (int z = Raylib.GetCharPressed(); z != 0; z = Raylib.GetCharPressed()) { // 0 = nichts mehr getippt
                if (z == '+') neu *= 1.15f;
                if (z == '-') neu /= 1.15f;
                if (z == '*') {
                    camera.Vfov = camera.Vfov < 20f ? 20f : camera.Vfov < 45f ? 45f : camera.Vfov < 90f ? 90f : 20f; // nächstgrößere Stufe, nach 90 wieder 20
                    camera.Initialize();  // Viewport neu
                    Array.Clear(accum);   // Summen mit dem alten Blickwinkel weg
                    passes = 0; } }
            neu = Math.Clamp(neu, 0.05f, 20f);
            if (neu != helligkeit) {
                beiHelligkeit(neu / helligkeit); // nur die Änderung weitergeben
                helligkeit = neu;
                Array.Clear(accum);   // Summen mit der alten Helligkeit weg
                passes = 0; }
            // Ein Durchgang mehr, dann Durchschnitt (Summe / Anzahl) auf die Grafikkarte. Schluss bei samplesPerPixel aus der JSON
            if (passes < camera.SamplesPerPixel) {
                camera.RenderPass(world, accum);
                passes++;
                for (int k = 0; k < accum.Length; k++) {
                    var (r, g, b) = Camera.ToBytes(accum[k] / passes);
                    pixels[k] = new Color(r, g, b, (byte)255); }
                Raylib.UpdateTexture(texture, pixels); }
            Raylib.BeginDrawing();

            Raylib.ClearBackground(Color.Black);
            Raylib.DrawTexture(texture, 0, 0, Color.White); // Fenster = Auflösung, 1 Bildpixel = 1 Fensterpixel
            Raylib.DrawText($"Samples: {passes}", 10, 10, 20, Color.White);
            Raylib.DrawFPS(10, 40);
            Raylib.DrawText($"Lampen: {helligkeit * 100f:F0} %", 10, 70, 20, Color.White);
            Raylib.DrawText($"Vfov: {camera.Vfov:F0}", 10, 100, 20, Color.White);
            Raylib.EndDrawing(); }
        Raylib.UnloadTexture(texture);
        Raylib.CloseWindow(); } }

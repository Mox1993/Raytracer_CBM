using System.Numerics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
namespace Raytracer.Core;
public class Camera {
    // Einstellungen
    public float AspectRatio { get; set; } = 16f / 9f; //Breite / Höhe
    public int ImageWidth { get; set; } = 400;         //Breite in Pixeln
    public int SamplesPerPixel { get; set; } = 100;    //Strahlen/Pixel
    public int MaxDepth { get; set; } = 50;            //max. Abpraller/Strahl
    public float Vfov { get; set; } = 90f;             //senkrechter Blickwinkel in Grad
    public Vector3 LookFrom { get; set; } = Vector3.Zero;      //hier steht die Kamera
    public Vector3 LookAt { get; set; } = new(0f, 0f, -1f);    //dahin schaut sie
    public Vector3 VUp { get; set; } = Vector3.UnitY;          //was ist "oben"
    public float DefocusAngle { get; set; } = 0f;      //Öffnungswinkel der Linse in Grad, 0 = alles scharf
    public float FocusDist { get; set; } = 10f;        //Abstand zur scharfen Ebene
    public Vector3 SkyColor { get; set; } = new(0.5f, 0.7f, 1.0f); //Himmel oben (Blau), nach unten Verlauf zu Weiß
    public float SkyStrength { get; set; } = 1f;       //Helligkeit des Himmels: 1 = normal, 0 = schwarz
    // Daraus berechnet
    private int _imageHeight;
    [System.Text.Json.Serialization.JsonIgnore] // berechnet, gehört nicht in die Szenen-Datei
    public int ImageHeight => _imageHeight; // stimmt erst nach Initialize()
    private Vector3 _center;      // Kameraposition
    private Vector3 _pixel00Loc;  // Mitte von Pixel (0,0)
    private Vector3 _pixelDeltaU; // Schritt ein Pixel nach rechts
    private Vector3 _pixelDeltaV; // Schritt ein Pixel nach unten
    private Vector3 _u, _v, _w;   // Kamera-Basis: rechts, oben, nach hinten (weg vom Blick)
    private Vector3 _defocusDiskU; // Linsenscheibe: Radius-Vektor nach rechts
    private Vector3 _defocusDiskV; // Linsenscheibe: Radius-Vektor nach oben
    public void Render(IHittable world, string path) {
        Initialize();
        var colors = new Vector3[ImageWidth * _imageHeight];
        // Teil 1: rechnen, parallel. Jede Zeile schreibt nur in ihren eigenen Bereich -> kein lock nötig
        Parallel.For(0, _imageHeight, j => {
            for (int i = 0; i < ImageWidth; i++) {
                // Viele Strahlen pro Pixel, Farben mitteln
                var sum = Vector3.Zero;
                for (int s = 0; s < SamplesPerPixel; s++)
                    sum += RayColor(GetRay(i, j), MaxDepth, world);
                colors[j * ImageWidth + i] = sum / SamplesPerPixel; } });
        // Teil 2: ins Bild schreiben, normal auf einem Thread
        using var image = new Image<Rgb24>(ImageWidth, _imageHeight);
        for (int j = 0; j < _imageHeight; j++)
            for (int i = 0; i < ImageWidth; i++) {
                var (r, g, b) = ToBytes(colors[j * ImageWidth + i]);
                image[i, j] = new Rgb24(r, g, b); }
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        image.SaveAsPng(path); }
    // Ein Durchgang: 1 Strahl pro Pixel, auf den Puffer addieren
    public void RenderPass(IHittable world, Vector3[] accum) {
        Parallel.For(0, _imageHeight, j => {
            for (int i = 0; i < ImageWidth; i++)
                accum[j * ImageWidth + i] += RayColor(GetRay(i, j), MaxDepth, world); }); }
    // Gemittelte Farbe -> Bytes: Linear -> Gamma 2, auf [0, 1] begrenzen, auf 0..255 strecken
    public static (byte R, byte G, byte B) ToBytes(Vector3 color) {
        var intensity = new Interval(0f, 1f);
        float r = intensity.Clamp(LinearToGamma(color.X));
        float g = intensity.Clamp(LinearToGamma(color.Y));
        float b = intensity.Clamp(LinearToGamma(color.Z));
        return ((byte)(255.999f * r), (byte)(255.999f * g), (byte)(255.999f * b)); }
    // Gamma 2: Wurzel ziehen, negative Werte -> 0
    private static float LinearToGamma(float x) => x > 0f ? MathF.Sqrt(x) : 0f;
    // Einstellungen geändert -> neu aufrufen
    public void Initialize() {
        _imageHeight = Math.Max(1, (int)(ImageWidth / AspectRatio));
        _center = LookFrom;
        // Viewport: Höhe aus dem Blickwinkel, Breite aus dem tatsächlichen Seitenverhältnis
        float theta = Vfov * MathF.PI / 180f; // Grad -> Bogenmaß
        float h = MathF.Tan(theta / 2f);
        float viewportHeight = 2f * h * FocusDist; // Viewport liegt in der scharfen Ebene
        float viewportWidth = viewportHeight * ImageWidth / _imageHeight;
        //Kamera-Basis (Reihenfolge bei Cross wichtig, sonst Bild gespiegelt)
        _w = Vector3.Normalize(LookFrom - LookAt);
        _u = Vector3.Normalize(Vector3.Cross(VUp, _w));
        _v = Vector3.Cross(_w, _u); // schon Länge 1, da _w und _u senkrecht und normiert
        //Vektoren: U nach rechts, V nach unten
        var viewportU = viewportWidth * _u;
        var viewportV = viewportHeight * -_v; // Minus, weil Pixel nach unten zählen
        //Schrittweite
        _pixelDeltaU = viewportU / ImageWidth;
        _pixelDeltaV = viewportV / _imageHeight;
        //Ecke, oben, links v. Viewport & Camera center
        var viewportUpperLeft = _center
                                - FocusDist * _w
                                - viewportU / 2f
                                - viewportV / 2f;
        _pixel00Loc = viewportUpperLeft + 0.5f * (_pixelDeltaU + _pixelDeltaV);
        //Linsenscheibe für Tiefenunschärfe
        float defocusRadius = FocusDist * MathF.Tan(DefocusAngle / 2f * MathF.PI / 180f);
        _defocusDiskU = _u * defocusRadius;
        _defocusDiskV = _v * defocusRadius; }
    //Strahl durch zufällige Stelle innerhalb von Pixel
    private Ray GetRay(int i, int j) {
        float offX = Random.Shared.NextSingle() - 0.5f; // -0.5 .. +0.5
        float offY = Random.Shared.NextSingle() - 0.5f;
        var pixelSample = _pixel00Loc
                          + (i + offX) * _pixelDeltaU
                          + (j + offY) * _pixelDeltaV;
        var origin = DefocusAngle <= 0f ? _center : DefocusDiskSample();
        return new Ray(origin, pixelSample - origin); }
    //Zufälliger Startpunkt auf der Linsenscheibe um die Kamera
    private Vector3 DefocusDiskSample() {
        var p = MathUtil.RandomInUnitDisk();
        return _center + p.X * _defocusDiskU + p.Y * _defocusDiskV; }
    private Vector3 RayColor(in Ray ray, int depth, IHittable world) {
        // Keine Abpraller mehr übrig -> kein Licht
        if (depth <= 0)
            return Vector3.Zero;
        if (world.Hit(ray, new Interval(0.001f, float.PositiveInfinity), out var rec)) {
            var emitted = rec.Material.Emitted(rec); // eigenes Licht, nur bei Lampen nicht 0
            // Das Material entscheidet: neuer Strahl + wie viel Licht pro Kanal übrig bleibt
            if (rec.Material.Scatter(ray, rec, out var attenuation, out var scattered))
                return emitted + attenuation * RayColor(scattered, depth - 1, world); // kanalweise R·R, G·G, B·B
            return emitted; } // Lampe: ihr Licht, sonst 0 = verschluckt
        // Himmelsverlauf
        var unit = Vector3.Normalize(ray.Direction);
        float a = 0.5f * (unit.Y + 1f); //[-1, 1] -> [0, 1]
        return SkyStrength * Vector3.Lerp(Vector3.One, SkyColor, a); } } // unten Weiß, oben SkyColor



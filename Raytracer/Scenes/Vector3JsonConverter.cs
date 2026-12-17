using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Raytracer.Scenes;
// Liest [x, y, z] aus JSON als Vector3 und schreibt Vector3 wieder als [x, y, z]
public class Vector3JsonConverter : JsonConverter<Vector3> {
    public override Vector3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
        var zahlen = JsonSerializer.Deserialize<float[]>(ref reader, options)
                     ?? throw new JsonException("Vektor fehlt");
        if (zahlen.Length != 3)
            throw new JsonException($"Vektor braucht 3 Zahlen, hat aber {zahlen.Length}");
        return new Vector3(zahlen[0], zahlen[1], zahlen[2]); }
    public override void Write(Utf8JsonWriter writer, Vector3 value, JsonSerializerOptions options) {
        // In eine Zeile, mit Punkt als Dezimaltrenner (Invariant), egal welche Spracheinstellung
        writer.WriteRawValue(FormattableString.Invariant($"[{value.X}, {value.Y}, {value.Z}]")); } }

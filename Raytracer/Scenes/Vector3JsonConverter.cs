using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Raytracer.Scenes;
// Vector3 <-> [x, y, z]. Ohne das schreibt System.Text.Json nur {}, weil X, Y, Z Felder sind und keine Properties
public class Vector3JsonConverter : JsonConverter<Vector3> {
    public override Vector3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("Vektor muss so aussehen: [x, y, z]");
        var v = new Vector3(ReadZahl(ref reader), ReadZahl(ref reader), ReadZahl(ref reader));
        if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray)
            throw new JsonException("Vektor braucht genau 3 Zahlen: [x, y, z]");
        return v; }
    private static float ReadZahl(ref Utf8JsonReader reader) {
        if (!reader.Read() || reader.TokenType != JsonTokenType.Number)
            throw new JsonException("Vektor braucht genau 3 Zahlen: [x, y, z]");
        return reader.GetSingle(); }
    // Als Rohtext, damit der Vektor trotz WriteIndented in einer Zeile bleibt. InvariantCulture: Punkt statt Komma
    public override void Write(Utf8JsonWriter writer, Vector3 value, JsonSerializerOptions options) =>
        writer.WriteRawValue(string.Create(CultureInfo.InvariantCulture, $"[{value.X}, {value.Y}, {value.Z}]")); }

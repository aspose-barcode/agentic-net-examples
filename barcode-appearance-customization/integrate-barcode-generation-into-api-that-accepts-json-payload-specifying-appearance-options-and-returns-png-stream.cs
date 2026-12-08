// Title: Barcode Generation from JSON Payload to PNG Base64 Output
// Description: Demonstrates parsing a JSON request that defines barcode appearance, generating the barcode with Aspose.BarCode, and returning the image as a Base64‑encoded PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator, EncodeTypes, and related parameter classes to create customized barcodes. Typical scenarios include web APIs that accept client‑specified barcode settings (colors, dimensions, padding, rotation) and need to deliver the resulting image in a common format such as PNG. Developers often need to map JSON payloads to Aspose.BarCode parameters, resolve symbology types dynamically, and stream the output without writing to disk.
// Prompt: Integrate barcode generation into an API that accepts JSON payload specifying appearance options and returns a PNG stream.
// Tags: barcode, symbology, generation, json, png, aspose.barcode, csharp, api, appearance

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation from a JSON payload and outputs a Base64‑encoded PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Parses a sample JSON request, configures the barcode generator,
    /// and writes the PNG image as a Base64 string to the console.
    /// </summary>
    static void Main()
    {
        // Sample JSON payload representing a client request
        string jsonPayload = @"{
            ""symbology"": ""QR"",
            ""codeText"": ""https://example.com"",
            ""appearance"": {
                ""barColor"": ""#0000FF"",
                ""backColor"": ""#FFFFFF"",
                ""xDimension"": 2.5,
                ""rotationAngle"": 0,
                ""padding"": { ""left"": 5, ""top"": 5, ""right"": 5, ""bottom"": 5 }
            }
        }";

        // Deserialize JSON into a strongly‑typed request model
        var request = JsonSerializer.Deserialize<BarcodeRequest>(jsonPayload);
        if (request == null)
        {
            Console.WriteLine("Invalid request payload.");
            return;
        }

        // Resolve the requested symbology string to a BaseEncodeType instance
        BaseEncodeType encodeType = ResolveEncodeType(request.Symbology);
        if (encodeType == null)
        {
            Console.WriteLine($"Unknown symbology: {request.Symbology}");
            return;
        }

        // Create the barcode generator with the resolved type and provided code text
        using (var generator = new BarcodeGenerator(encodeType, request.CodeText))
        {
            // Apply optional appearance settings from the request
            if (request.Appearance != null)
            {
                if (!string.IsNullOrEmpty(request.Appearance.BarColor))
                {
                    generator.Parameters.Barcode.BarColor = ParseColor(request.Appearance.BarColor);
                }
                if (!string.IsNullOrEmpty(request.Appearance.BackColor))
                {
                    generator.Parameters.BackColor = ParseColor(request.Appearance.BackColor);
                }
                if (request.Appearance.XDimension.HasValue)
                {
                    generator.Parameters.Barcode.XDimension.Point = request.Appearance.XDimension.Value;
                }
                if (request.Appearance.RotationAngle.HasValue)
                {
                    generator.Parameters.RotationAngle = request.Appearance.RotationAngle.Value;
                }
                if (request.Appearance.Padding != null)
                {
                    var p = request.Appearance.Padding;
                    if (p.Left.HasValue)   generator.Parameters.Barcode.Padding.Left.Point   = p.Left.Value;
                    if (p.Top.HasValue)    generator.Parameters.Barcode.Padding.Top.Point    = p.Top.Value;
                    if (p.Right.HasValue)  generator.Parameters.Barcode.Padding.Right.Point  = p.Right.Value;
                    if (p.Bottom.HasValue) generator.Parameters.Barcode.Padding.Bottom.Point = p.Bottom.Value;
                }
            }

            // Render the barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                byte[] pngBytes = ms.ToArray();

                // Convert PNG bytes to Base64 for easy transport (e.g., JSON response)
                string base64 = Convert.ToBase64String(pngBytes);
                Console.WriteLine("PNG Base64 Output:");
                Console.WriteLine(base64);
            }
        }
    }

    /// <summary>
    /// Resolves a symbology name (e.g., "QR") to the corresponding <see cref="BaseEncodeType"/> field in <see cref="EncodeTypes"/>.
    /// Returns null if the name cannot be resolved.
    /// </summary>
    static BaseEncodeType ResolveEncodeType(string symbologyName)
    {
        if (string.IsNullOrEmpty(symbologyName))
            return null;

        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static);
        if (field == null)
            return null;

        return field.GetValue(null) as BaseEncodeType;
    }

    /// <summary>
    /// Parses a hexadecimal color string (e.g., "#FF00FF") into an <see cref="Aspose.Drawing.Color"/>.
    /// Defaults to black if the input is null or empty.
    /// </summary>
    static Color ParseColor(string hex)
    {
        if (string.IsNullOrEmpty(hex))
            return Color.Black;

        string clean = hex.TrimStart('#');
        if (clean.Length == 6)
            clean = "FF" + clean; // prepend full opacity if alpha is missing

        int argb = Convert.ToInt32(clean, 16);
        return Color.FromArgb(argb);
    }

    // Request model classes ----------------------------------------------------

    /// <summary>
    /// Represents the incoming JSON request for barcode generation.
    /// </summary>
    class BarcodeRequest
    {
        public string Symbology { get; set; }
        public string CodeText { get; set; }
        public AppearanceOptions Appearance { get; set; }
    }

    /// <summary>
    /// Holds optional appearance settings for the generated barcode.
    /// </summary>
    class AppearanceOptions
    {
        public string BarColor { get; set; }
        public string BackColor { get; set; }
        public float? XDimension { get; set; }
        public float? RotationAngle { get; set; }
        public PaddingOptions Padding { get; set; }
    }

    /// <summary>
    /// Defines padding values (in points) for each side of the barcode.
    /// </summary>
    class PaddingOptions
    {
        public float? Left { get; set; }
        public float? Top { get; set; }
        public float? Right { get; set; }
        public float? Bottom { get; set; }
    }
}
// Title: Serialize and Recreate Barcode Captions via JSON
// Description: Demonstrates how to capture barcode text and caption settings, serialize them to JSON, and reload the settings to generate an identical barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation and customization category. It shows how to use BarcodeGenerator, EncodeTypes, and caption parameters to create barcodes, persist their visual configuration with System.Text.Json, and reconstruct the same appearance later. Developers working with dynamic barcode creation, configuration persistence, or automated testing often need to serialize settings for reuse or version control.
// Prompt: Serialize barcode text and caption settings to JSON, then reload them to recreate identical barcode appearances.
// Tags: barcode, json, serialization, caption, aspose.barcode, pdf417, image

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Simple DTO that mirrors the properties of a barcode caption used by Aspose.BarCode.
/// </summary>
public class CaptionSettings
{
    public bool Visible { get; set; }
    public string Text { get; set; }
    public string FontFamily { get; set; }
    public float FontSizePoint { get; set; }
    public int TextColorArgb { get; set; }
    public float PaddingLeft { get; set; }
    public float PaddingTop { get; set; }
    public float PaddingRight { get; set; }
    public float PaddingBottom { get; set; }
}

/// <summary>
/// DTO that captures the essential barcode generation settings, including caption configurations.
/// </summary>
public class BarcodeSettings
{
    public string CodeText { get; set; }
    public string Symbology { get; set; }
    public CaptionSettings CaptionAbove { get; set; }
    public CaptionSettings CaptionBelow { get; set; }
}

/// <summary>
/// Demonstrates serialization of barcode text and caption settings to JSON and recreation of the barcode from those settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode with captions, saves its settings to JSON, then rebuilds the same barcode from the JSON file.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Define file paths
        string originalImagePath = Path.Combine(outputDir, "original.png");
        string recreatedImagePath = Path.Combine(outputDir, "recreated.png");
        string jsonPath = Path.Combine(outputDir, "settings.json");

        // -----------------------------------------------------------------
        // Create initial barcode with captions
        // -----------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample123"))
        {
            // Configure caption placed above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionAbove.Font.FamilyName = "Arial";
            generator.Parameters.CaptionAbove.Font.Size.Point = 14f;
            generator.Parameters.CaptionAbove.TextColor = Color.Green;
            generator.Parameters.CaptionAbove.Padding.Left.Point = 5f;
            generator.Parameters.CaptionAbove.Padding.Top.Point = 5f;
            generator.Parameters.CaptionAbove.Padding.Right.Point = 5f;
            generator.Parameters.CaptionAbove.Padding.Bottom.Point = 5f;

            // Configure caption placed below the barcode
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";
            generator.Parameters.CaptionBelow.Font.FamilyName = "Times New Roman";
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;
            generator.Parameters.CaptionBelow.TextColor = Color.Blue;
            generator.Parameters.CaptionBelow.Padding.Left.Point = 3f;
            generator.Parameters.CaptionBelow.Padding.Top.Point = 3f;
            generator.Parameters.CaptionBelow.Padding.Right.Point = 3f;
            generator.Parameters.CaptionBelow.Padding.Bottom.Point = 3f;

            // Save the original barcode image
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // Extract current settings into DTOs for serialization
            var settings = new BarcodeSettings
            {
                CodeText = "Sample123",
                Symbology = "Pdf417",
                CaptionAbove = new CaptionSettings
                {
                    Visible = generator.Parameters.CaptionAbove.Visible,
                    Text = generator.Parameters.CaptionAbove.Text,
                    FontFamily = generator.Parameters.CaptionAbove.Font.FamilyName,
                    FontSizePoint = generator.Parameters.CaptionAbove.Font.Size.Point,
                    TextColorArgb = generator.Parameters.CaptionAbove.TextColor.ToArgb(),
                    PaddingLeft = generator.Parameters.CaptionAbove.Padding.Left.Point,
                    PaddingTop = generator.Parameters.CaptionAbove.Padding.Top.Point,
                    PaddingRight = generator.Parameters.CaptionAbove.Padding.Right.Point,
                    PaddingBottom = generator.Parameters.CaptionAbove.Padding.Bottom.Point
                },
                CaptionBelow = new CaptionSettings
                {
                    Visible = generator.Parameters.CaptionBelow.Visible,
                    Text = generator.Parameters.CaptionBelow.Text,
                    FontFamily = generator.Parameters.CaptionBelow.Font.FamilyName,
                    FontSizePoint = generator.Parameters.CaptionBelow.Font.Size.Point,
                    TextColorArgb = generator.Parameters.CaptionBelow.TextColor.ToArgb(),
                    PaddingLeft = generator.Parameters.CaptionBelow.Padding.Left.Point,
                    PaddingTop = generator.Parameters.CaptionBelow.Padding.Top.Point,
                    PaddingRight = generator.Parameters.CaptionBelow.Padding.Right.Point,
                    PaddingBottom = generator.Parameters.CaptionBelow.Padding.Bottom.Point
                }
            };

            // Serialize settings to a formatted JSON file
            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
        }

        // -----------------------------------------------------------------
        // Load settings from JSON and recreate the barcode
        // -----------------------------------------------------------------
        string loadedJson = File.ReadAllText(jsonPath);
        var loadedSettings = JsonSerializer.Deserialize<BarcodeSettings>(loadedJson);

        // Resolve the symbology enum value from its string name
        var field = typeof(EncodeTypes).GetField(loadedSettings.Symbology);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {loadedSettings.Symbology}");
            return;
        }
        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Recreate barcode using the deserialized settings
        using (var generator = new BarcodeGenerator(encodeType, loadedSettings.CodeText))
        {
            // Apply caption above settings
            var ca = loadedSettings.CaptionAbove;
            generator.Parameters.CaptionAbove.Visible = ca.Visible;
            generator.Parameters.CaptionAbove.Text = ca.Text;
            generator.Parameters.CaptionAbove.Font.FamilyName = ca.FontFamily;
            generator.Parameters.CaptionAbove.Font.Size.Point = ca.FontSizePoint;
            generator.Parameters.CaptionAbove.TextColor = Color.FromArgb(ca.TextColorArgb);
            generator.Parameters.CaptionAbove.Padding.Left.Point = ca.PaddingLeft;
            generator.Parameters.CaptionAbove.Padding.Top.Point = ca.PaddingTop;
            generator.Parameters.CaptionAbove.Padding.Right.Point = ca.PaddingRight;
            generator.Parameters.CaptionAbove.Padding.Bottom.Point = ca.PaddingBottom;

            // Apply caption below settings
            var cb = loadedSettings.CaptionBelow;
            generator.Parameters.CaptionBelow.Visible = cb.Visible;
            generator.Parameters.CaptionBelow.Text = cb.Text;
            generator.Parameters.CaptionBelow.Font.FamilyName = cb.FontFamily;
            generator.Parameters.CaptionBelow.Font.Size.Point = cb.FontSizePoint;
            generator.Parameters.CaptionBelow.TextColor = Color.FromArgb(cb.TextColorArgb);
            generator.Parameters.CaptionBelow.Padding.Left.Point = cb.PaddingLeft;
            generator.Parameters.CaptionBelow.Padding.Top.Point = cb.PaddingTop;
            generator.Parameters.CaptionBelow.Padding.Right.Point = cb.PaddingRight;
            generator.Parameters.CaptionBelow.Padding.Bottom.Point = cb.PaddingBottom;

            // Save the recreated barcode image
            generator.Save(recreatedImagePath, BarCodeImageFormat.Png);
        }

        // Output file locations for verification
        Console.WriteLine($"Original barcode saved to: {originalImagePath}");
        Console.WriteLine($"Settings JSON saved to: {jsonPath}");
        Console.WriteLine($"Recreated barcode saved to: {recreatedImagePath}");
    }
}
// Title: Generate Postal Barcode with Custom Colors from JSON
// Description: Demonstrates loading a JSON color configuration, applying custom bar and background colors to a Planet (postal) barcode, and saving it as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode appearance using the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat. Typical use cases include branding, visual integration, and meeting specific printing requirements where custom colors and dimensions are needed. Developers often need to read external configuration (e.g., JSON) to apply dynamic styling before exporting the barcode to common image formats.
// Prompt: Generate a postal barcode using a custom color scheme defined in a JSON configuration and save as JPEG.
// Tags: postal barcode, color customization, json configuration, jpeg output, aspose.barcode, barcode generation

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that reads a JSON file to configure custom colors and optional short bar height,
/// generates a Planet (postal) barcode, and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Simple POCO representing the JSON color configuration.
    /// </summary>
    class ColorConfig
    {
        public string BarColorHex { get; set; }
        public string BackColorHex { get; set; }
        public float? ShortBarHeight { get; set; }
    }

    /// <summary>
    /// Parses a hexadecimal color string (e.g., "#FF112233" or "112233") into an Aspose.Drawing.Color.
    /// </summary>
    /// <param name="hex">Hexadecimal color string.</param>
    /// <returns>Corresponding Color object.</returns>
    static Color ParseHexColor(string hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
            throw new ArgumentException("Hex color string is null or empty.");

        // Remove leading '#' if present.
        hex = hex.TrimStart('#');

        // 6 characters = RGB, 8 characters = ARGB.
        if (hex.Length == 6)
        {
            int r = Convert.ToInt32(hex.Substring(0, 2), 16);
            int g = Convert.ToInt32(hex.Substring(2, 2), 16);
            int b = Convert.ToInt32(hex.Substring(4, 2), 16);
            return Color.FromArgb(r, g, b);
        }
        else if (hex.Length == 8)
        {
            int a = Convert.ToInt32(hex.Substring(0, 2), 16);
            int r = Convert.ToInt32(hex.Substring(2, 2), 16);
            int g = Convert.ToInt32(hex.Substring(4, 2), 16);
            int b = Convert.ToInt32(hex.Substring(6, 2), 16);
            return Color.FromArgb(a, r, g, b);
        }
        else
        {
            throw new ArgumentException($"Invalid hex color format: {hex}");
        }
    }

    /// <summary>
    /// Entry point. Loads configuration, generates the barcode with custom colors, and saves it as JPEG.
    /// </summary>
    static void Main()
    {
        // Path to the JSON configuration file.
        string configPath = "colorConfig.json";

        // Verify that the configuration file exists.
        if (!File.Exists(configPath))
        {
            Console.WriteLine($"Configuration file not found: {configPath}");
            return;
        }

        // Deserialize JSON into ColorConfig object.
        ColorConfig config;
        try
        {
            string json = File.ReadAllText(configPath);
            config = JsonSerializer.Deserialize<ColorConfig>(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to read or parse configuration: {ex.Message}");
            return;
        }

        // Default colors (fallback) in case JSON does not provide them.
        Color barColor = Color.Black;
        Color backColor = Color.White;

        // Apply colors from configuration, handling any parsing errors.
        try
        {
            if (!string.IsNullOrEmpty(config.BarColorHex))
                barColor = ParseHexColor(config.BarColorHex);
            if (!string.IsNullOrEmpty(config.BackColorHex))
                backColor = ParseHexColor(config.BackColorHex);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Color parsing error: {ex.Message}");
            return;
        }

        // Ensure output directory exists.
        string outputDir = "Output";
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "PostalBarcode.jpg");

        // Create and configure the barcode generator.
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Apply custom bar and background colors.
            generator.Parameters.Barcode.BarColor = barColor;
            generator.Parameters.BackColor = backColor;

            // Apply optional short bar height if specified in the JSON.
            if (config.ShortBarHeight.HasValue)
                generator.Parameters.Barcode.Postal.ShortBarHeight.Point = config.ShortBarHeight.Value;

            // Example size settings (optional adjustments).
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Save the generated barcode as a JPEG image.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
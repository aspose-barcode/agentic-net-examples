// Title: Generate QR Code barcode using Aspose.BarCode with settings from appsettings.json
// Description: Demonstrates how to create a QR Code barcode, applying generation parameters read from a JSON configuration file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and QR-specific parameters such as XDimension, error correction level, margin, and resolution. Developers often need to customize barcode appearance and output format based on external configuration, and this snippet shows typical patterns for loading settings, applying them to the generator, and saving the image.
// Prompt: Generate a QR Code barcode and configure generation parameters through appsettings JSON file.
// Tags: qr code, barcode generation, configuration, json, aspose.barcode, image output

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates QR Code generation with configurable parameters loaded from a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Simple POCO representing the JSON configuration for barcode generation.
    /// </summary>
    class BarcodeConfig
    {
        public string CodeText { get; set; }
        public float? XDimension { get; set; }
        public string ErrorLevel { get; set; }
        public float? Margin { get; set; }
        public float? Resolution { get; set; }
        public string OutputPath { get; set; }
    }

    /// <summary>
    /// Entry point. Loads configuration, creates a QR Code barcode, applies settings, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine the path to the JSON configuration file.
        string configFile = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        BarcodeConfig config = LoadConfig(configFile);

        // Use defaults if configuration values are missing.
        string codeText = string.IsNullOrEmpty(config.CodeText) ? "Sample QR Code" : config.CodeText;
        string outputPath = string.IsNullOrEmpty(config.OutputPath)
            ? Path.Combine(AppContext.BaseDirectory, "qr.png")
            : config.OutputPath;

        // Initialize the barcode generator for QR Code symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, ""))
        {
            // Set the text to encode using UTF-8 encoding.
            generator.SetCodeText(codeText, Encoding.UTF8);

            // Apply optional X-dimension (module size) if provided.
            if (config.XDimension.HasValue)
                generator.Parameters.Barcode.XDimension.Point = config.XDimension.Value;

            // Apply optional error correction level if it can be parsed.
            if (!string.IsNullOrEmpty(config.ErrorLevel) &&
                Enum.TryParse<QRErrorLevel>(config.ErrorLevel, out var errLevel))
                generator.Parameters.Barcode.QR.ErrorLevel = errLevel;

            // Apply uniform margin (padding) around the barcode if specified.
            if (config.Margin.HasValue)
            {
                generator.Parameters.Barcode.Padding.Left.Point = config.Margin.Value;
                generator.Parameters.Barcode.Padding.Top.Point = config.Margin.Value;
                generator.Parameters.Barcode.Padding.Right.Point = config.Margin.Value;
                generator.Parameters.Barcode.Padding.Bottom.Point = config.Margin.Value;
            }

            // Apply image resolution if provided.
            if (config.Resolution.HasValue)
                generator.Parameters.Resolution = config.Resolution.Value;

            // Save the generated QR Code image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"QR Code generated and saved to: {outputPath}");
    }

    /// <summary>
    /// Loads barcode generation settings from a JSON file. Returns default settings if the file is missing or malformed.
    /// </summary>
    /// <param name="path">Full path to the JSON configuration file.</param>
    /// <returns>An instance of <see cref="BarcodeConfig"/> populated with values from the file.</returns>
    static BarcodeConfig LoadConfig(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine("Configuration file not found. Using default settings.");
            return new BarcodeConfig();
        }

        try
        {
            // Read the entire JSON content.
            string json = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            // Deserialize into the config object; fallback to defaults on null.
            return JsonSerializer.Deserialize<BarcodeConfig>(json, options) ?? new BarcodeConfig();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to read configuration: {ex.Message}");
            return new BarcodeConfig();
        }
    }
}
// Title: Generate QR Code and Export Settings to JSON
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, saving it as PNG, and serializing the generation settings to a JSON file for later reproducibility.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure QR Code parameters (size, error correction, version, colors) using the BarcodeGenerator class. Typical use cases include creating scannable QR codes for URLs or data and persisting the exact generation settings so the same barcode can be regenerated consistently. Developers often need to export settings for documentation, version control, or automated testing.
// Prompt: Generate QR Code barcode and serialize generation settings to JSON for reproducibility.
// Tags: qr code, barcode generation, json serialization, aspose.barcode, png output

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates QR Code generation and settings serialization using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code PNG and writes its generation parameters to a JSON file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Define file paths for barcode image and settings JSON
        string barcodePath = Path.Combine(outputDir, "qr.png");
        string settingsPath = Path.Combine(outputDir, "qr_settings.json");

        // Text to encode in QR code
        string codeText = "https://example.com";

        // Initialize generator with QR type and text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Configure QR code parameters: module size, error correction, version, colors
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;
            generator.Parameters.Barcode.QR.Version = QRVersion.Auto;
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save barcode image as PNG
            generator.Save(barcodePath, BarCodeImageFormat.Png);

            // Capture relevant settings into an anonymous object
            var settings = new
            {
                EncodeType = generator.BarcodeType.TypeName,
                CodeText = generator.CodeText,
                XDimension = generator.Parameters.Barcode.XDimension.Point,
                ErrorLevel = generator.Parameters.Barcode.QR.ErrorLevel.ToString(),
                Version = generator.Parameters.Barcode.QR.Version.ToString(),
                BarColor = generator.Parameters.Barcode.BarColor.ToString(),
                BackColor = generator.Parameters.BackColor.ToString()
            };

            // Serialize settings to formatted JSON and write to file
            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(settingsPath, json);
        }

        // Inform user of saved files
        Console.WriteLine($"QR code saved to: {barcodePath}");
        Console.WriteLine($"Settings saved to: {settingsPath}");
    }
}
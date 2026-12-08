// Title: Generate QR Code, serialize its settings to JSON, and recreate the barcode
// Description: Demonstrates how to create a QR Code with Aspose.BarCode, capture its configuration into a DTO, serialize it to JSON, and then deserialize to regenerate an identical barcode image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and customization category. It showcases the use of BarcodeGenerator, EncodeTypes, QRErrorLevel, QRVersion, and BarCodeImageFormat classes to configure QR Code parameters, serialize settings, and reproduce barcodes. Developers often need to persist barcode configurations for later reuse or for sharing across services, making JSON serialization a common practice.
// Prompt: Generate QR Code barcode and deserialize settings from JSON to recreate identical barcode.
// Tags: qr code, json serialization, barcode generation, aspose.barcode, c#

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR Code, saves its settings to JSON,
/// and recreates the same QR Code from the deserialized settings.
/// </summary>
class Program
{
    /// <summary>
    /// Simple DTO for persisting QR Code settings.
    /// </summary>
    class QrSettings
    {
        public string CodeText { get; set; }
        public float XDimension { get; set; }
        public string ErrorLevel { get; set; }
        public string Version { get; set; }
    }

    /// <summary>
    /// Entry point of the example. Generates an original QR Code, serializes its
    /// configuration, deserializes it, and creates an identical QR Code image.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for all output files
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeQrDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the original QR, recreated QR, and JSON settings
        string originalPath = Path.Combine(outputDir, "qr_original.png");
        string recreatedPath = Path.Combine(outputDir, "qr_recreated.png");
        string jsonPath = Path.Combine(outputDir, "qr_settings.json");

        // 1. Generate the original QR Code with specific settings
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;
            generator.Parameters.Barcode.QR.Version = QRVersion.Version05;
            generator.Save(originalPath, BarCodeImageFormat.Png);
        }

        // 2. Capture the settings into a DTO and serialize them to a formatted JSON file
        var settings = new QrSettings
        {
            CodeText = "Hello World",
            XDimension = 2f,
            ErrorLevel = QRErrorLevel.LevelH.ToString(),
            Version = QRVersion.Version05.ToString()
        };
        string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json);

        // 3. Read the JSON file and deserialize it back into a QrSettings object
        string readJson = File.ReadAllText(jsonPath);
        var deserialized = JsonSerializer.Deserialize<QrSettings>(readJson);

        // 4. Recreate an identical QR Code using the deserialized settings
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, deserialized.CodeText))
        {
            generator.Parameters.Barcode.XDimension.Point = deserialized.XDimension;

            // Convert string representations back to enum values
            if (Enum.TryParse<QRErrorLevel>(deserialized.ErrorLevel, out var errLevel))
                generator.Parameters.Barcode.QR.ErrorLevel = errLevel;

            if (Enum.TryParse<QRVersion>(deserialized.Version, out var qrVer))
                generator.Parameters.Barcode.QR.Version = qrVer;

            generator.Save(recreatedPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files
        Console.WriteLine("Original QR code saved to: " + originalPath);
        Console.WriteLine("Settings JSON saved to: " + jsonPath);
        Console.WriteLine("Recreated QR code saved to: " + recreatedPath);
    }
}
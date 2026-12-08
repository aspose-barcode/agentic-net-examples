// Title: Switching between HighPerformance and HighQuality barcode reading presets
// Description: Demonstrates how to generate a Code128 barcode and read it using Aspose.BarCode's HighPerformance and HighQuality quality settings.
// Category-Description: This example belongs to the Aspose.BarCode reading presets category. It showcases the use of BarcodeGenerator to create barcodes and BarCodeReader with QualitySettings to control decoding performance versus accuracy. Developers working with barcode recognition often need to balance speed and quality; the HighPerformance preset speeds up processing for large batches, while HighQuality maximizes detection reliability. The key API classes demonstrated are BarcodeGenerator, BarCodeReader, QualitySettings, and related enums.
// Prompt: Write documentation examples demonstrating how to switch between HighPerformance and HighQuality presets.
// Tags: barcode symbology, reading, preset, highperformance, highquality, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates switching between HighPerformance and HighQuality quality presets when reading barcodes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with two different quality presets, and outputs the results.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for the sample barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodePresetDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "sample.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // -------------------------------------------------
        // Read the barcode using the HighPerformance preset
        // -------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Set the quality setting to prioritize speed
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Perform the read operation
            var results = reader.ReadBarCodes();

            // Output the number of barcodes detected and their details
            Console.WriteLine("HighPerformance preset - Barcodes read: " + results.Length);
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // -------------------------------------------------
        // Read the barcode using the HighQuality preset
        // -------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Set the quality setting to prioritize detection accuracy
            reader.QualitySettings = QualitySettings.HighQuality;

            // Perform the read operation
            var results = reader.ReadBarCodes();

            // Output the number of barcodes detected and their details
            Console.WriteLine("HighQuality preset - Barcodes read: " + results.Length);
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}
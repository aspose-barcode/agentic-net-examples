// Title: Generate Code128 Barcode with 5% Width Reduction and Test Low‑Resolution Readability
// Description: This example creates a Code128 barcode with a 5 percent bar‑width reduction, saves it as a PNG, and verifies that it can be read using a low‑resolution (72 DPI) scanner simulation.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition for quality testing. It uses BarcodeGenerator to configure bar width reduction, resolution, and X‑dimension, then BarCodeReader to decode the image. Developers working on mobile or low‑resolution scanning scenarios often need to adjust these parameters to ensure readability.
// Prompt: Create a barcode with width reduction set to 5 percent and test readability on low‑resolution mobile scanners.
// Tags: code128, width reduction, low resolution, barcode generation, barcode recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Code128 barcode with a 5 percent bar‑width reduction,
/// save it as a PNG image, and verify its readability using a low‑resolution scanner simulation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, attempts to read it,
    /// and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated barcode image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate a Code128 barcode with 5% bar width reduction and low resolution (72 DPI).
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "TEST123"))
        {
            // Apply a 5% reduction to the bar width.
            generator.Parameters.Barcode.BarWidthReduction.Point = 5f;

            // Simulate a low‑resolution mobile scanner by setting the image resolution.
            generator.Parameters.Resolution = 72f;

            // Optionally set the module (X) size in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG file.
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created before attempting to read it.
        if (File.Exists(barcodePath))
        {
            // Initialize a reader for Code128 barcodes.
            using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
            {
                bool anyFound = false;

                // Iterate through all detected barcodes in the image.
                foreach (var result in reader.ReadBarCodes())
                {
                    anyFound = true;
                    Console.WriteLine($"Decoded Text: {result.CodeText}");
                    Console.WriteLine($"Reading Quality: {result.ReadingQuality}");
                }

                // Inform the user if no barcode was detected.
                if (!anyFound)
                {
                    Console.WriteLine("No barcode detected in the generated image.");
                }
            }
        }
        else
        {
            Console.WriteLine("Failed to generate the barcode image.");
        }

        // Clean up temporary files (optional). Errors during cleanup are ignored.
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored: cleanup failures should not interrupt the program flow.
        }
    }
}
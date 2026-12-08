// Title: Measure barcode recognition time for a high‑resolution PNG image
// Description: Generates a high‑resolution QR code PNG, loads it, and measures the time required for Aspose.BarCode to recognize the barcode using default settings.
// Category-Description: This example belongs to the Aspose.BarCode image generation and recognition category. It demonstrates how to use BarcodeGenerator to create high‑resolution barcode images and BarCodeReader to decode them. Typical scenarios include performance benchmarking, processing high‑DPI scans, and validating barcode readability in quality‑critical applications. Developers often need to generate barcodes at specific resolutions, read them from various image formats, and assess recognition speed.
// Prompt: Load a high‑resolution PNG image and measure barcode recognition time using default settings.
// Tags: barcode, qr, recognition, performance, png, highresolution, aspose.barcode, generation, reading

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a high‑resolution QR code image, then measuring the time required
/// to recognize the barcode using Aspose.BarCode's default settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary high‑resolution PNG barcode,
    /// reads it back, and reports recognition duration and results.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary directory to store the generated image.
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "highres.png");

        // --------------------------------------------------------------------
        // Generate a high‑resolution QR code and save it as a PNG file.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleHighResolution"))
        {
            // Set a higher resolution (e.g., 300 DPI) for better clarity.
            generator.Parameters.Resolution = 300;

            // Increase the module size (X dimension) to improve visual quality.
            generator.Parameters.Barcode.XDimension.Millimeters = 0.5f;

            // Save the barcode image to the temporary path.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the image file was successfully created.
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Measure barcode recognition time using default reader settings.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            Stopwatch watch = Stopwatch.StartNew();

            // Perform barcode detection and decoding.
            BarCodeResult[] results = reader.ReadBarCodes();

            watch.Stop();

            // Output performance metrics and decoded results.
            Console.WriteLine($"Recognition time: {watch.ElapsedMilliseconds} ms");
            Console.WriteLine($"Barcodes found: {results.Length}");

            foreach (var result in results)
            {
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directory.
        // --------------------------------------------------------------------
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome.
        }
    }
}
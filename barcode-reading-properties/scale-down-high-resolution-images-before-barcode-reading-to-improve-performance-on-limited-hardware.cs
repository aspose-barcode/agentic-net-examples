// Title: Scaling High‑Resolution Barcode Images for Faster Recognition
// Description: Demonstrates generating a high‑resolution barcode, scaling it down, and reading it using Aspose.BarCode to improve performance on limited hardware.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, Aspose.Drawing for image scaling, and BarCodeReader with QualitySettings for efficient barcode detection. Typical use cases include preparing large barcode images for mobile or embedded devices where memory and CPU resources are constrained.
// Prompt: Scale down high‑resolution images before barcode reading to improve performance on limited hardware.
// Tags: barcode symbology, image scaling, performance, generation, recognition, aspose.barcode, code128, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a high‑resolution barcode, scales it down,
/// and reads it to demonstrate performance‑optimized barcode recognition.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates temporary files, generates a barcode, scales the image,
    /// reads the barcode with high‑performance settings, and cleans up.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeScaleDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the high‑resolution and scaled images
        string highResPath = Path.Combine(tempFolder, "highres.png");
        string scaledPath = Path.Combine(tempFolder, "scaled.png");

        // ------------------------------------------------------------
        // Generate a high‑resolution barcode image (e.g., 2000 px width)
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Increase image size by setting a larger XDimension (module size)
            generator.Parameters.Barcode.XDimension.Point = 5f; // larger modules → larger image
            generator.Save(highResPath, BarCodeImageFormat.Png);
        }

        // Verify that the high‑resolution image was created successfully
        if (!File.Exists(highResPath))
        {
            Console.WriteLine("Failed to create high‑resolution barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Load the high‑resolution image and scale it down
        // ------------------------------------------------------------
        using (var original = new Bitmap(highResPath))
        {
            // Target width for the scaled image; height is calculated to preserve aspect ratio
            int targetWidth = 500;
            int targetHeight = (int)(original.Height * (targetWidth / (float)original.Width));

            // Create a new bitmap with the target dimensions
            using (var scaled = new Bitmap(targetWidth, targetHeight))
            {
                // Draw the original image onto the scaled bitmap
                using (var graphics = Graphics.FromImage(scaled))
                {
                    graphics.DrawImage(original, 0, 0, targetWidth, targetHeight);
                }

                // Optionally save the scaled image for inspection
                scaled.Save(scaledPath, ImageFormat.Png);

                // ------------------------------------------------------------
                // Read barcodes from the scaled image using high‑performance settings
                // ------------------------------------------------------------
                using (var reader = new BarCodeReader(scaled, DecodeType.Code128))
                {
                    // Apply a preset that favors speed over accuracy
                    reader.QualitySettings = QualitySettings.HighPerformance;

                    // Further improve performance by using minimal XDimension mode
                    reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                    reader.QualitySettings.MinimalXDimension = 2f;

                    bool anyFound = false;
                    foreach (var result in reader.ReadBarCodes())
                    {
                        anyFound = true;
                        Console.WriteLine($"CodeText: {result.CodeText}");
                        Console.WriteLine($"Type: {result.CodeTypeName}");
                        Console.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                    }

                    if (!anyFound)
                    {
                        Console.WriteLine("No barcodes detected in the scaled image.");
                    }
                }
            }
        }

        // ------------------------------------------------------------
        // Clean up temporary files (optional)
        // ------------------------------------------------------------
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any errors that occur during cleanup
        }
    }
}
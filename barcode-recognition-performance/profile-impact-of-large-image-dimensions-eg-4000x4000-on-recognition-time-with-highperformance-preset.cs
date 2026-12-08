// Title: Barcode recognition performance on large images with HighPerformance preset
// Description: Demonstrates generating a QR code, embedding it in a 4000x4000 PNG canvas, and measuring recognition time using the HighPerformance quality preset.
// Category-Description: This example belongs to the Aspose.BarCode performance profiling category, illustrating how to use BarcodeGenerator, BarCodeReader, and QualitySettings to assess processing speed on large images. Developers often need to benchmark recognition time for high‑resolution scans in industrial or document‑processing scenarios, and this snippet shows the typical workflow for creating test images, applying the HighPerformance preset, and capturing elapsed time.
// Prompt: Profile the impact of large image dimensions (e.g., 4000x4000) on recognition time with HighPerformance preset.
// Tags: qr, barcode-generation, barcode-recognition, png, highperformance, aspose.barcode

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a large image containing a QR barcode,
/// then measures the time required to recognize the barcode using the
/// HighPerformance quality preset.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder for the generated image
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodePerf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        string barcodePath = Path.Combine(tempFolder, "largeBarcode.png");

        // --------------------------------------------------------------------
        // Generate a simple QR barcode and place it on a large 4000x4000 canvas
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            // Create the barcode bitmap
            using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
            {
                // Create a large blank canvas
                using (Bitmap canvas = new Bitmap(4000, 4000, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(canvas))
                    {
                        // Fill the canvas with white background
                        g.Clear(Color.White);

                        // Calculate coordinates to center the barcode
                        int x = (canvas.Width - barcodeBmp.Width) / 2;
                        int y = (canvas.Height - barcodeBmp.Height) / 2;

                        // Draw the barcode onto the canvas
                        g.DrawImage(barcodeBmp, x, y, barcodeBmp.Width, barcodeBmp.Height);
                    }

                    // Save the combined image as PNG
                    canvas.Save(barcodePath, ImageFormat.Png);
                }
            }
        }

        // Verify that the image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Recognize the barcode using the HighPerformance preset and measure time
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply the HighPerformance quality settings
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Start timing
            Stopwatch sw = Stopwatch.StartNew();

            // Perform barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Stop timing
            sw.Stop();

            // Output performance metrics and results
            Console.WriteLine($"Recognition time (HighPerformance) on 4000x4000 image: {sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"Barcodes found: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories
        // --------------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}
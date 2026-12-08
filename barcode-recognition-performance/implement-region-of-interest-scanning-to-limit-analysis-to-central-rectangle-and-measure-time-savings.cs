// Title: Region‑of‑Interest Barcode Scanning with Performance Measurement
// Description: Demonstrates how to limit barcode recognition to a central rectangle of an image and compares the processing time against a full‑image scan.
// Category-Description: This example belongs to the Aspose.BarCode scanning category, showcasing the use of BarCodeReader with a region of interest (ROI). It highlights key API classes such as BarcodeGenerator, BarCodeReader, and Rectangle, which are commonly used for generating barcodes, recognizing them, and optimizing performance by focusing on specific image areas. Developers often need ROI scanning to speed up processing in high‑resolution images or when the barcode location is known.
// Prompt: Implement region‑of‑interest scanning to limit analysis to a central rectangle and measure time savings.
// Tags: barcode, qr, region-of-interest, scanning, performance, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR code, scanning it using full‑image and region‑of‑interest methods,
/// and reporting the time taken for each approach.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates a QR code image, performs two scans (full and ROI),
    /// outputs results and timing, then cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeRegionDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "qr.png");

        // Generate a QR barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code Text"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // -------------------------------------------------
        // Full image scan
        // -------------------------------------------------
        Stopwatch swFull = new Stopwatch();
        using (var readerFull = new BarCodeReader(imagePath, DecodeType.QR))
        {
            swFull.Start();                                   // Start timing full scan
            BarCodeResult[] resultsFull = readerFull.ReadBarCodes();
            swFull.Stop();                                    // Stop timing

            Console.WriteLine("Full scan results:");
            foreach (var result in resultsFull)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // -------------------------------------------------
        // Region‑of‑interest (central rectangle) scan
        // -------------------------------------------------
        Stopwatch swRegion = new Stopwatch();
        using (var bmp = new Bitmap(imagePath))
        {
            // Define a rectangle that covers the central half of the image
            int rectWidth = bmp.Width / 2;
            int rectHeight = bmp.Height / 2;
            int rectX = (bmp.Width - rectWidth) / 2;
            int rectY = (bmp.Height - rectHeight) / 2;
            var rect = new Rectangle(rectX, rectY, rectWidth, rectHeight);

            using (var readerRegion = new BarCodeReader(bmp, rect, DecodeType.QR))
            {
                swRegion.Start();                              // Start timing ROI scan
                BarCodeResult[] resultsRegion = readerRegion.ReadBarCodes();
                swRegion.Stop();                               // Stop timing

                Console.WriteLine("Region scan results:");
                foreach (var result in resultsRegion)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }

        // Output timing comparison between full and ROI scans
        Console.WriteLine($"Full scan time: {swFull.ElapsedMilliseconds} ms");
        Console.WriteLine($"Region scan time: {swRegion.ElapsedMilliseconds} ms");

        // Cleanup temporary files and directory
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}
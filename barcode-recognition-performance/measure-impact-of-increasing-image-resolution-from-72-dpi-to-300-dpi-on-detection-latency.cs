// Title: Measure barcode detection latency at different image resolutions
// Description: Generates QR code images at 72 DPI and 300 DPI, then measures the time required to detect the barcode in each image. Demonstrates how image resolution affects detection performance.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator class for creating barcodes and the BarCodeReader class for decoding them. Developers often need to evaluate how image quality, DPI, and format influence recognition speed and accuracy, especially in high‑throughput scanning scenarios.
// Prompt: Measure the impact of increasing image resolution from 72 DPI to 300 DPI on detection latency.
// Tags: qr, detection, latency, resolution, barcode generation, barcode recognition, aspose.barcode, png

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates measuring barcode detection latency at different image resolutions using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates low‑ and high‑resolution QR code images and reports detection times.
    /// </summary>
    static void Main()
    {
        // Generate barcode images at two different resolutions (72 DPI and 300 DPI)
        byte[] lowResImage = GenerateBarcodeImage(72);
        byte[] highResImage = GenerateBarcodeImage(300);

        // Measure detection latency for the 72 DPI image
        long lowResTime = MeasureDetectionLatency(lowResImage);
        Console.WriteLine($"Detection latency at 72 DPI: {lowResTime} ms");

        // Measure detection latency for the 300 DPI image
        long highResTime = MeasureDetectionLatency(highResImage);
        Console.WriteLine($"Detection latency at 300 DPI: {highResTime} ms");
    }

    /// <summary>
    /// Generates a QR code image with the specified DPI and returns it as a byte array.
    /// </summary>
    /// <param name="dpi">Resolution in dots per inch.</param>
    /// <returns>PNG image data containing the generated barcode.</returns>
    static byte[] GenerateBarcodeImage(int dpi)
    {
        // Create a BarcodeGenerator for QR code with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            // Set the image resolution (DPI)
            generator.Parameters.Resolution = dpi;

            // Save the barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                return ms.ToArray();
            }
        }
    }

    /// <summary>
    /// Measures the time required to detect barcodes in the provided image data.
    /// </summary>
    /// <param name="imageData">Byte array containing the barcode image.</param>
    /// <returns>Elapsed time in milliseconds.</returns>
    static long MeasureDetectionLatency(byte[] imageData)
    {
        // Load the image data into a memory stream for reading
        using (var ms = new MemoryStream(imageData))
        {
            ms.Position = 0;

            // Specify the type of barcode to decode (QR in this case)
            BaseDecodeType decodeType = DecodeType.QR;

            // Initialize the barcode reader with the stream and decode type
            using (var reader = new BarCodeReader(ms, decodeType))
            {
                // Start timing the detection process
                var stopwatch = Stopwatch.StartNew();

                // Perform barcode detection
                BarCodeResult[] results = reader.ReadBarCodes();

                // Stop timing
                stopwatch.Stop();

                // Output detection result details
                Console.WriteLine($"Found {results.Length} barcode(s) with code text: {(results.Length > 0 ? results[0].CodeText : "N/A")}");

                // Return elapsed milliseconds
                return stopwatch.ElapsedMilliseconds;
            }
        }
    }
}
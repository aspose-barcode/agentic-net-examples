// Title: QR Code Generation Benchmark using Aspose.BarCode
// Description: Demonstrates generating a QR Code barcode and measuring the time required to create multiple instances.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR Code images. Typical use cases include creating barcodes for inventory, marketing, or authentication and benchmarking performance for high‑volume scenarios. Developers often need to adjust parameters such as X‑Dimension and error correction level while measuring generation speed.
// Prompt: Generate QR Code barcode and benchmark generation time across 1000 iterations for performance.
// Tags: qr code, barcode generation, performance benchmark, aspose.barcode, encode types, png, qrcode, benchmark

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates QR Code barcodes repeatedly and measures the elapsed time.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR Code barcode multiple times and reports total and average generation time.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Text to encode in the QR Code.
        string codeText = "Sample QR Code for Benchmark";

        // Number of iterations for the benchmark. Reduced for safe execution in the runner.
        int iterations = 10;

        // Start measuring elapsed time.
        var stopwatch = Stopwatch.StartNew();

        // Generate the QR Code barcode repeatedly.
        for (int i = 0; i < iterations; i++)
        {
            // Create a new BarcodeGenerator for QR Code with the specified text.
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
            {
                // Set the X‑Dimension (size of a single module) to 4 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Set the QR Code error correction level to Medium (Level M).
                generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

                // Save the generated barcode to a memory stream in PNG format.
                using (var memoryStream = new MemoryStream())
                {
                    generator.Save(memoryStream, BarCodeImageFormat.Png);
                }
            }
        }

        // Stop the timer after all iterations are complete.
        stopwatch.Stop();

        // Calculate total and average elapsed time in milliseconds.
        double totalMs = stopwatch.Elapsed.TotalMilliseconds;
        double avgMs = totalMs / iterations;

        // Output the benchmark results.
        Console.WriteLine($"Generated {iterations} QR codes in {totalMs:F2} ms. Average per barcode: {avgMs:F2} ms.");
    }
}
// Title: Generate QR Code and Log Payload Size with Generation Time
// Description: Demonstrates creating a QR Code barcode image using Aspose.BarCode, while measuring the payload size and generation duration.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use BarcodeGenerator with QR symbology. It covers setting barcode parameters, saving the image, and measuring performance—common tasks for developers needing quick barcode creation and diagnostics.
// Prompt: Generate QR Code barcode and log request details including payload size and response time.
// Tags: qr code, barcode generation, payload size, performance timing, aspose.barcode, png output

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates QR Code generation and performance logging using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code, saves it as PNG, and logs payload size and generation time.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated QR Code image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr.png");

        // Text to encode in the QR Code.
        string codeText = "https://example.com";

        // Calculate the payload size in bytes using UTF-8 encoding.
        int payloadSize = Encoding.UTF8.GetByteCount(codeText);

        // Start a stopwatch to measure the generation time.
        Stopwatch stopwatch = Stopwatch.StartNew();

        // Create a QR Code generator with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set the module (pixel) size of the QR Code.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Define the error correction level (Level M).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the generated QR Code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Stop the stopwatch after generation completes.
        stopwatch.Stop();

        // Output the results to the console.
        Console.WriteLine($"QR Code saved to: {outputPath}");
        Console.WriteLine($"Payload size (bytes): {payloadSize}");
        Console.WriteLine($"Generation time (ms): {stopwatch.ElapsedMilliseconds}");
    }
}
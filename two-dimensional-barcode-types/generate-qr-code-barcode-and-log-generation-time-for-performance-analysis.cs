// Title: Generate QR Code and Measure Generation Time
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, saving it as PNG, and logging the time taken to generate the barcode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with QR symbology. It shows configuring barcode parameters such as X‑dimension and error correction level, saving the image, and measuring performance—common tasks for developers who need to generate barcodes quickly and assess runtime efficiency.
// Prompt: Generate a QR Code barcode and log generation time for performance analysis.
// Tags: qr code, barcode generation, performance measurement, aspose.barcode, png output

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates QR Code generation and performance timing using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code, saves it, and logs the generation time.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_generated.png");

        // Text to encode into the QR Code
        string codeText = "Performance test QR code";

        // Start the stopwatch to measure generation time
        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        // Create a BarcodeGenerator for QR symbology with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Configure barcode parameters: set X-dimension and error correction level
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the generated QR Code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Stop the stopwatch after generation is complete
        stopwatch.Stop();

        // Output the file location and the elapsed time in milliseconds
        Console.WriteLine($"QR Code saved to: {outputPath}");
        Console.WriteLine($"Generation time: {stopwatch.ElapsedMilliseconds} ms");
    }
}
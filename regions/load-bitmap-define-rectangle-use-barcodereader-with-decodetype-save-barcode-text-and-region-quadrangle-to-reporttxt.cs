// Title: Load bitmap, decode barcode, and write results to a text report
// Description: This example loads a generated barcode image, defines a rectangle region, uses BarCodeReader to decode all supported barcode types, and writes the decoded text and quadrangle coordinates to a report file.
// Category-Description: Demonstrates Aspose.BarCode reading operations, focusing on the BarCodeReader, DecodeType, and BarcodeResult classes. Typical use cases include extracting barcode data from images and obtaining geometric information about the barcode region for further processing or validation. Developers working with barcode recognition often need to generate sample images, read multiple symbologies, and log results for analysis.
// Prompt: Load bitmap, define Rectangle, use BarCodeReader with DecodeType, save barcode text and region quadrangle to report.txt.
// Tags: barcode, qr, reading, region, quadrangle, report, aspose.barcode, csharp, file-io

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates loading a bitmap, defining a region, decoding barcodes, and saving results to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, reads it, and writes decoded information to a text file.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Path for the generated barcode image
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple QR barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Define a rectangle (example region, not used further in this sample)
        var rect = new Rectangle(0, 0, 200, 200);

        // Path for the report file that will contain decoded data
        string reportPath = Path.Combine(tempFolder, "report.txt");
        File.WriteAllText(reportPath, string.Empty); // Clear any existing content

        // Read barcodes from the generated image using all supported decode types
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Prepare lines with decoded text and quadrangle coordinates
                string line1 = $"CodeText: {result.CodeText}";
                string line2 = $"Quadrangle: {result.Region.Quadrangle}";

                // Append the information to the report file
                File.AppendAllText(reportPath, line1 + Environment.NewLine);
                File.AppendAllText(reportPath, line2 + Environment.NewLine);
                File.AppendAllText(reportPath, Environment.NewLine);
            }
        }

        // Inform the user where the report was written
        Console.WriteLine($"Report written to: {reportPath}");
    }
}
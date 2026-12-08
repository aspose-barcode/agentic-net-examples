// Title: Measure barcode detection vs image loading time using Stopwatch
// Description: Demonstrates how to generate a QR barcode, load the image, and use Stopwatch to time the image loading and barcode detection phases.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category. It shows how to use BarcodeGenerator to create barcodes, Bitmap for image handling, and BarCodeReader for detection. Developers often need to benchmark performance of loading images and decoding barcodes in applications such as inventory scanning, document processing, or real‑time analytics.
// Prompt: Use a Stopwatch to measure time spent in barcode detection versus image loading.
// Tags: barcode symbology, performance measurement, qr code, image loading, detection timing, aspose.barcode, aspose.barcode.generation, aspose.barcode.recognition

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a QR barcode, loads the image, and measures
/// the time taken for image loading and barcode detection using Stopwatch.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a sample QR barcode and save it to the file
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Measure image loading time
        Stopwatch loadWatch = Stopwatch.StartNew();
        using (var bitmap = new Bitmap(imagePath))
        {
            loadWatch.Stop();
            Console.WriteLine($"Image loading time: {loadWatch.ElapsedMilliseconds} ms");

            // Measure barcode detection time
            BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
            using (var reader = new BarCodeReader(bitmap, decodeType))
            {
                Stopwatch detectWatch = Stopwatch.StartNew();
                reader.ReadBarCodes();
                detectWatch.Stop();

                Console.WriteLine($"Barcode detection time: {detectWatch.ElapsedMilliseconds} ms");
                Console.WriteLine($"Barcodes found: {reader.FoundCount}");
                foreach (BarCodeResult result in reader.FoundBarCodes)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}
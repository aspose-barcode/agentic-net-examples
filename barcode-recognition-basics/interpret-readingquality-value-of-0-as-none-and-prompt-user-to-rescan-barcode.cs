// Title: QR Barcode Generation and Reading Quality Evaluation
// Description: Generates a QR code, reads it, and reports the reading quality, treating a quality of 0 as none and prompting for a rescan.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use the BarcodeGenerator class to create a QR barcode image and the BarCodeReader class to decode it. Typical use cases include creating barcodes for inventory, tickets, or authentication and validating scan quality in automated systems. Developers often need to assess ReadingQuality to decide whether a barcode scan is reliable.
// Prompt: Interpret a ReadingQuality value of 0 as none and prompt the user to rescan the barcode.
// Tags: qr,barcode,generation,recognition,readingquality,aspose.barcode,csharp,console

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates QR barcode generation, reading, and quality assessment using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, reads it, and evaluates its reading quality.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple QR barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Test"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the barcode from the saved image and evaluate its reading quality
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                foreach (BarCodeResult result in results)
                {
                    double quality = result.ReadingQuality;

                    // Interpret a quality of 0 as none and prompt for a rescan
                    if (quality == 0)
                    {
                        Console.WriteLine("Reading quality is none. Please rescan the barcode.");
                    }
                    else
                    {
                        Console.WriteLine($"Reading quality: {quality}");
                        Console.WriteLine($"Code Type: {result.CodeTypeName}");
                        Console.WriteLine($"Code Text: {result.CodeText}");
                    }
                }
            }
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}
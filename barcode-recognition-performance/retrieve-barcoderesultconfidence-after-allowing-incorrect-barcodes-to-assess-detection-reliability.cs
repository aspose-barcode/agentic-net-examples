// Title: Retrieve Barcode Confidence with AllowIncorrectBarcodes Setting
// Description: Demonstrates how to read a barcode image and obtain the Confidence value while toggling the AllowIncorrectBarcodes quality setting to evaluate detection reliability.
// Category-Description: This example belongs to the Aspose.BarCode reading and quality‑settings category. It showcases the BarCodeReader class together with its QualitySettings property, illustrating typical use cases such as enabling or disabling AllowIncorrectBarcodes to control how strictly the library validates detected symbols. Developers working with barcode recognition often need to assess detection reliability, making the Confidence and ReadingQuality metrics essential for downstream decision‑making.
// Prompt: Retrieve BarCodeResult.Confidence after allowing incorrect barcodes to assess detection reliability.
// Tags: barcode, confidence, allowincorrectbarcodes, qualitysettings, barcodereader, aspose.barcode, qr, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a QR code, reads it twice with different
/// AllowIncorrectBarcodes settings, and outputs the confidence and reading
/// quality for each detected barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates a barcode, reads it with
    /// AllowIncorrectBarcodes set to false and true, prints the results,
    /// and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Path for the generated QR code image
        string barcodePath = Path.Combine(tempFolder, "sample_qr.png");

        // Generate a simple QR barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode with AllowIncorrectBarcodes disabled (strict mode)
        // ------------------------------------------------------------
        Console.WriteLine("AllowIncorrectBarcodes: false");
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Disable acceptance of incorrectly detected barcodes
            reader.QualitySettings.AllowIncorrectBarcodes = false;

            // Perform the read operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Output the number of barcodes found
            Console.WriteLine($"Barcodes read: {results.Length}");

            // Display details for each detected barcode
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}:{result.CodeText} | Confidence:{result.Confidence} | ReadingQuality:{result.ReadingQuality}");
            }
        }

        // ------------------------------------------------------------
        // Read the barcode with AllowIncorrectBarcodes enabled (lenient mode)
        // ------------------------------------------------------------
        Console.WriteLine("AllowIncorrectBarcodes: true");
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Enable acceptance of incorrectly detected barcodes
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the read operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Output the number of barcodes found
            Console.WriteLine($"Barcodes read: {results.Length}");

            // Display details for each detected barcode
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}:{result.CodeText} | Confidence:{result.Confidence} | ReadingQuality:{result.ReadingQuality}");
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect demo output
        }
    }
}
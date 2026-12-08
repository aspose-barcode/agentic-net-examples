// Title: QR Code Generation and QR-Only Decoding Example
// Description: Demonstrates how to generate a QR barcode image and then read it while restricting the decoder to QR symbology.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating QR codes and BarCodeReader with DecodeType to limit scanning to specific symbologies. Developers often need to generate barcodes and then validate or extract data from images, especially when only certain barcode types are expected, making selective decoding essential for performance and accuracy.
// Prompt: Set DecodeType to QR before reading an image to limit recognition to QR symbology only.
// Tags: qr, barcode generation, barcode recognition, decode type, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Generates a QR barcode, saves it to a temporary file, and reads it back using QR‑only decoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary directory, generates a QR code image,
    /// reads the image with DecodeType set to QR, outputs the result, and cleans up.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define the full path for the QR code image
        string imagePath = Path.Combine(tempDir, "qr.png");

        // Generate a QR barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello QR"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode, limiting recognition to QR symbology only
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Detected Type: {result.CodeTypeName}");
                Console.WriteLine($"Code Text: {result.CodeText}");
            }
        }

        // Clean up temporary files and directory
        try
        {
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}
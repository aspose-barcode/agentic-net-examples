// Title: Read barcodes from a JPEG file using BarCodeReader
// Description: Demonstrates generating a QR code image, saving it as JPEG, and then reading barcode data from the image using Aspose.BarCode's BarCodeReader.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes and BarCodeReader to detect and decode them from image files. Developers commonly use these APIs for automated scanning, inventory management, and document processing where barcode extraction from various image formats is required.
// Prompt: Read barcodes from a JPEG file using BarCodeReader constructor and retrieve detection results.
// Tags: barcode, qr, read, jpeg, aspose.barcode, generation, recognition, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that creates a QR code image, saves it as JPEG, and reads the barcode back using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR code, writes it to a temporary JPEG file,
    /// reads the barcode using <see cref="BarCodeReader"/>, and outputs detection details.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample.jpg");

        // Generate a sample QR barcode and save as JPEG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Verify the image file exists
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read barcodes from the JPEG file using BarCodeReader
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
            }
            else
            {
                // Output details for each detected barcode
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"Type: {result.CodeTypeName}");
                    Console.WriteLine($"Text: {result.CodeText}");
                    Console.WriteLine($"Quality: {result.ReadingQuality}");

                    var rect = result.Region.Rectangle;
                    Console.WriteLine($"Region - X:{rect.X}, Y:{rect.Y}, Width:{rect.Width}, Height:{rect.Height}, Angle:{result.Region.Angle}");
                    Console.WriteLine();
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
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}
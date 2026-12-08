// Title: Barcode detection within a custom region of interest
// Description: Demonstrates how to limit barcode recognition to a specific rectangular area of an image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image processing collection, showcasing the use of BarcodeGenerator for creating barcodes and BarCodeReader with a defined Region of Interest (ROI) for selective detection. Typical scenarios include scanning documents where only a portion contains barcodes, improving performance and accuracy. Developers often work with EncodeTypes, DecodeType, and image classes such as Bitmap and Rectangle to control generation and recognition workflows.
// Prompt: Use custom region of interest to limit barcode detection to a specific area of an image.
// Tags: barcode symbology, detection, region of interest, qrcode, aspose.barcode, image processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR code, then reads it back using a
/// custom region of interest to demonstrate selective barcode detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeRegionDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Full path for the generated barcode image.
        string imagePath = Path.Combine(tempFolder, "barcode.png");

        // Generate a QR code image and save it as PNG.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Define a rectangular region of interest (ROI) – adjust dimensions as needed.
        var region = new Rectangle(0, 0, 200, 200);

        // Read barcodes only within the specified ROI.
        using (var bitmap = new Bitmap(imagePath))
        using (var reader = new BarCodeReader(bitmap, region, DecodeType.QR))
        {
            Console.WriteLine("Reading barcodes within the defined region:");
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files and folder.
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any errors that occur during cleanup.
        }
    }
}
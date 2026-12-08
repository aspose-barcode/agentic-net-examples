// Title: Specify Target Region for Barcode Recognition
// Description: Demonstrates how to define a rectangular region in an image to limit barcode detection to that area using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category. It shows how to use the BarCodeReader with a target region (Rectangle) to focus detection, a common requirement when only a portion of an image contains barcodes. Developers often need to improve performance or avoid false positives by restricting the scan area, using classes such as BarcodeGenerator, BarCodeReader, Rectangle, and Bitmap.
/// Prompt: Specify a rectangular target region before recognition to limit barcode detection to a defined area of the image.
/// Tags: barcode, region, recognition, code128, aspose.barcode, image processing, rectangle, decode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode, defining a target region, and recognizing the barcode only within that region.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates a barcode image, sets a rectangular region, and reads the barcode within that region.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder for demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeRegionDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "code128.png");

        // Generate a Code128 barcode and save it as PNG
        string codeText = "1234567890";
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the image and define a target region (full image in this example)
        using (var bitmap = new Bitmap(barcodePath))
        {
            var targetRegion = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // Recognize barcodes only within the specified region
            using (var reader = new BarCodeReader(bitmap, targetRegion, DecodeType.Code128))
            {
                Console.WriteLine("Reading barcodes within the defined region:");
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
                }
            }
        }

        // Clean up temporary files (optional)
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup not critical for demo
        }
    }
}
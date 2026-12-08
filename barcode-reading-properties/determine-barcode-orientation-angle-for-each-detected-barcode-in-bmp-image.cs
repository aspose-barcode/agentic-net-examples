// Title: Determine barcode orientation angle for each detected barcode in a BMP image
// Description: This example generates a Code128 barcode, saves it as a BMP file, then reads the image to detect the barcode and outputs its orientation angle.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition workflow, focusing on extracting the orientation angle of detected barcodes. It uses BarcodeGenerator for creating barcodes, BarCodeReader for detection, and accesses BarCodeResult.Region.Angle. Typical use cases include image analysis, automated quality checks, and aligning barcode scanning hardware. Developers working with barcode image processing often need to retrieve orientation data to correct skew or validate placement.
// Prompt: Determine barcode orientation angle for each detected barcode in a BMP image.
// Tags: barcode orientation, code128, bmp, generation, recognition, aspose.barcode, angle detection

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to generate a barcode, save it as BMP, read it back, and output the orientation angle of each detected barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates a sample barcode image, reads it, prints orientation angles, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeOrientationDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the sample BMP image
        string imagePath = Path.Combine(tempFolder, "sample.bmp");

        // Generate a Code128 barcode with sample data and save it as a BMP file
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the sample image.");
            return;
        }

        // Initialize a barcode reader to detect Code128 barcodes in the BMP image
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Iterate through all detected barcodes and output their details
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Code Type: {result.CodeTypeName}");
                Console.WriteLine($"Code Text: {result.CodeText}");
                Console.WriteLine($"Orientation Angle: {result.Region.Angle} degrees");
                Console.WriteLine();
            }
        }

        // Attempt to delete the temporary files and folder; ignore any cleanup errors
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Cleanup failures are non‑critical for this demo
        }
    }
}
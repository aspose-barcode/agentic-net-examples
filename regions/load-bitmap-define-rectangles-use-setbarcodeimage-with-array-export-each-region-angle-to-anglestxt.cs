// Title: Demonstrate barcode generation, region-based reading, and angle extraction
// Description: This example creates a Code128 barcode image, defines multiple rectangular regions, reads each region, and records the detected barcode angle to a text file.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator to create barcodes and BarCodeReader with SetBarCodeImage for multi‑region processing. Typical use cases include batch scanning of known areas within an image, extracting orientation data, and exporting results. Developers often need to work with Bitmap, Rectangle, and result properties like Region.Angle when handling barcode orientation.
// Prompt: Load bitmap, define Rectangles, use SetBarCodeImage with array, export each region angle to angles.txt.
// Tags: code128, barcode-generation, barcode-recognition, png, txt, barcodereader, barcodegenerator, rectangle, bitmap

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Entry point for the barcode generation and region‑based angle extraction example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a barcode image, reads it from defined regions, and writes each region's angle to a text file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeExample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the angles output
        string barcodeImagePath = Path.Combine(tempFolder, "sample_barcode.png");
        string anglesOutputPath = Path.Combine(tempFolder, "angles.txt");

        // Generate a sample Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodeImagePath, BarCodeImageFormat.Png);
        }

        // Ensure the barcode image was created successfully
        if (!File.Exists(barcodeImagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the generated bitmap for further processing
        using (var bitmap = new Bitmap(barcodeImagePath))
        {
            // Define two target rectangles: the full image and a centered half‑size region
            Rectangle rectFull = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            Rectangle rectHalf = new Rectangle(bitmap.Width / 4, bitmap.Height / 4, bitmap.Width / 2, bitmap.Height / 2);
            Rectangle[] targetRegions = new Rectangle[] { rectFull, rectHalf };

            // Collect angle information for each detected barcode
            List<string> angleLines = new List<string>();

            // Initialize the barcode reader and assign the bitmap with the defined regions
            using (var reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bitmap, targetRegions);

                // Iterate through all detected barcodes in the specified regions
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    double angle = result.Region.Angle;
                    angleLines.Add($"CodeType:{result.CodeTypeName}, Angle:{angle}");
                }
            }

            // Write the collected angle data to the output text file
            File.WriteAllLines(anglesOutputPath, angleLines);
        }

        // Inform the user where the angles file was saved
        Console.WriteLine($"Angles written to: {anglesOutputPath}");
    }
}
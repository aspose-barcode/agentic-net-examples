// Title: Real-time barcode detection using FoundBarCodes property
// Description: Generates a Code128 barcode, saves it to a temporary file, and reads it multiple times while displaying detection results via the FoundBarCodes collection.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use the BarcodeGenerator class to create barcodes and the BarCodeReader class to recognize them. Developers commonly need to generate barcodes for labeling and then validate or extract information from images in real‑time scenarios, often iterating over the FoundBarCodes collection to obtain detailed results such as type, text, region, and angle.
// Prompt: Design a UI component that displays real‑time barcode detection results using FoundBarCodes property updates.
// Tags: code128, barcode generation, barcode recognition, foundbarcodes, real-time detection, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a barcode, reading it multiple times, and outputting real‑time detection results using the FoundBarCodes property.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it repeatedly, and prints detection details to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated barcode image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the barcode image file.
        string barcodePath = Path.Combine(tempFolder, "sample_barcode.png");

        // Generate a simple Code128 barcode and save it as a PNG file.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Perform multiple read attempts to demonstrate how FoundBarCodes updates after each read.
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            // Initialize the reader for all supported barcode types.
            using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
            {
                // Execute the recognition process.
                reader.ReadBarCodes();

                // Output the number of barcodes found in this attempt.
                Console.WriteLine($"Attempt {attempt}: FoundCount = {reader.FoundCount}");

                // Iterate through each detected barcode and display detailed information.
                foreach (BarCodeResult result in reader.FoundBarCodes)
                {
                    var rect = result.Region.Rectangle;
                    Console.WriteLine($"  Type: {result.CodeTypeName}");
                    Console.WriteLine($"  Text: {result.CodeText}");
                    Console.WriteLine($"  Region: X={rect.X}, Y={rect.Y}, Width={rect.Width}, Height={rect.Height}");
                    Console.WriteLine($"  Angle: {result.Region.Angle}");
                }
            }
        }

        // Clean up temporary files and directories.
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit.
        }
    }
}
// Title: Rotate MaxiCode barcode and save as GIF
// Description: Generates a MaxiCode barcode, rotates it 90 degrees, and saves the result as a GIF image.
// Category-Description: This example demonstrates Aspose.BarCode's barcode generation capabilities, focusing on image manipulation such as rotation and format conversion. It uses the BarcodeGenerator class with EncodeTypes.MaxiCode, adjusts rotation via Parameters.RotationAngle, and saves the output using BarCodeImageFormat. Developers often need to customize barcode orientation and export formats for integration into reports, labels, or web assets.
// Prompt: Rotate a generated MaxiCode barcode by 90 degrees and save the rotated image as GIF.
// Tags: maxicode, rotation, gif, barcode generation, aspose.barcode, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a MaxiCode barcode, rotate it, and save it as a GIF image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, generates the barcode, applies rotation, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the rotated GIF file.
        string outputPath = Path.Combine(outputDir, "MaxiCodeRotated.gif");

        // Initialize the barcode generator for MaxiCode with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample"))
        {
            // Rotate the barcode image by 90 degrees.
            generator.Parameters.RotationAngle = 90f;

            // Set the X-dimension (module size) in pixels for better visual quality.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the rotated barcode as a GIF image.
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the file was saved.
        Console.WriteLine("Barcode saved to " + outputPath);
    }
}
// Title: Generate Code16K barcode with custom aspect ratio and quiet zone, export as PNG
// Description: Creates a Code16K barcode, modifies its aspect ratio and right quiet zone coefficient, and saves the image as a PNG file.
// Category-Description: This example demonstrates barcode generation using Aspose.BarCode for .NET, focusing on configuring symbology-specific parameters such as aspect ratio and quiet zone. It utilizes the BarcodeGenerator class with EncodeTypes.Code16K and shows how to adjust XDimension, AspectRatio, and QuietZoneRightCoef before saving to an image format. Developers working with barcode creation, customization, and image export can refer to this pattern for other symbologies.
// Prompt: Produce a Code16K barcode, adjust both AspectRatio and QuietZoneRightCoef, and export the result as PNG.
// Tags: code16k, barcode, generation, aspectratio, quietzone, png, aspose.barcode, .net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code16K barcode, customize its aspect ratio and right quiet zone,
/// and save the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code16K.png");

        // Initialize the barcode generator with Code16K symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the module (X) size in pixels; this controls the basic bar width.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Adjust the aspect ratio (recommended value > 8) to influence barcode height.
            generator.Parameters.Barcode.Code16K.AspectRatio = 10;

            // Increase the quiet zone on the right side (minimum value is 1) to add extra padding.
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 15;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Code16K barcode saved to: {outputPath}");
    }
}
// Title: Generate a MaxiCode barcode in Mode4 with default aspect ratio
// Description: Demonstrates creating a MaxiCode barcode using Aspose.BarCode, setting the mode to Mode4 and aspect ratio to 1, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on MaxiCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCode-specific parameters such as Mode and AspectRatio. Developers often need to generate MaxiCode barcodes for shipping and logistics applications, adjusting settings to meet industry standards.
// Prompt: Produce a MaxiCode with AspectRatio set to 1 (default) in Mode4 and save the image as PNG.
// Tags: maxicode, barcode generation, png, aspnet, aspose.barcode, encode types, mode4, aspectratio

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode in Mode4 with default aspect ratio and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode4.png");

        // Initialize the barcode generator for MaxiCode symbology with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
        {
            // Set the size of a single barcode module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 15;

            // Configure MaxiCode to use Mode4 (standard mode for certain applications)
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;

            // Set the aspect ratio to 1 (default value) to maintain square modules
            generator.Parameters.Barcode.MaxiCode.AspectRatio = 1f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved image for user reference
        Console.WriteLine($"MaxiCode saved to {outputPath}");
    }
}
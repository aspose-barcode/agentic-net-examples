// Title: Generate MaxiCode barcode with custom aspect ratio in Mode5
// Description: Demonstrates creating a MaxiCode barcode, setting its aspect ratio to 0.75, selecting Mode5, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on MaxiCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCode-specific parameters such as AspectRatio and Mode. Developers often need to customize MaxiCode settings for logistics and tracking applications, adjusting dimensions and modes to meet industry standards.
// Prompt: Produce a MaxiCode with AspectRatio set to 0.75 in Mode5 and save the image as PNG.
// Tags: maxicode, barcode generation, aspectratio, mode5, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with a specific aspect ratio and mode, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "maxicode_mode5.png");

        // Initialize the barcode generator for MaxiCode with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode Mode5"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 15;

            // Configure MaxiCode-specific settings
            generator.Parameters.Barcode.MaxiCode.AspectRatio = 0.75f; // Desired aspect ratio
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode5; // Select Mode5

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user of the saved file location
        Console.WriteLine($"MaxiCode saved to {outputPath}");
    }
}
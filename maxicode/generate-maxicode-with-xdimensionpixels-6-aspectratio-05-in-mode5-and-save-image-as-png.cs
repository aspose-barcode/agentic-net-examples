// Title: Generate MaxiCode barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a MaxiCode barcode, setting XDimension to 6 pixels and aspect ratio to 0.5 in Mode5, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on MaxiCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCode-specific parameters such as XDimension, AspectRatio, and Mode. Developers often need to customize MaxiCode settings for logistics and shipping applications, and this snippet illustrates the typical workflow for generating and exporting the barcode image.
// Prompt: Generate MaxiCode with XDimension.Pixels 6, AspectRatio 0.5 in Mode5, and save the image as PNG.
// Tags: maxicode, barcode generation, xdimension, aspectratio, mode5, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with custom XDimension and aspect ratio,
/// using Mode5, and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "maxicode.png");

        // Initialize barcode generator for MaxiCode with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
        {
            // Set the size of each module (pixel) to 6
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Adjust the aspect ratio to 0.5 for the MaxiCode symbol
            generator.Parameters.Barcode.MaxiCode.AspectRatio = 0.5f;

            // Choose Mode5, suitable for specific data encoding requirements
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode5;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}
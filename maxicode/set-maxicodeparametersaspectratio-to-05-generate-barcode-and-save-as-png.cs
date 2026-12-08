// Title: Generate MaxiCode barcode with custom aspect ratio and save as PNG
// Description: Demonstrates setting the MaxiCode aspect ratio to 0.5, generating the barcode, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and MaxiCode-specific settings. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create and export barcodes. Developers often need to customize visual properties of barcodes for printing or digital display, and this snippet provides a clear pattern for doing so.
// Prompt: Set MaxiCodeParameters.AspectRatio to 0.5, generate the barcode, and save as PNG.
// Tags: maxicode, aspectratio, barcode generation, png, aspose.barcode, encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MaxiCode barcode with a specific aspect ratio and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeAspectRatio0.5.png");

        // Initialize the barcode generator for MaxiCode symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
        {
            // Set the X dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 15;

            // Adjust the aspect ratio of the MaxiCode to 0.5.
            generator.Parameters.Barcode.MaxiCode.AspectRatio = 0.5f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
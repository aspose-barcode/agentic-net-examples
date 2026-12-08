// Title: Generate MaxiCode barcode in Mode 4 and save as PNG
// Description: Demonstrates how to configure MaxiCodeParameters.Mode to Mode4 using Aspose.BarCode, generate the barcode, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on MaxiCode symbology configuration. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCodeMode classes to produce a MaxiCode barcode, a common requirement for shipping and logistics applications. Developers often need to set specific MaxiCode modes to meet industry standards, and this snippet illustrates the typical steps for such tasks.
// Prompt: Set MaxiCodeParameters.Mode to Mode4 and generate the barcode image, saving it as PNG.
// Tags: maxicode, mode4, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode in Mode 4 and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures the barcode generator, sets the MaxiCode mode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode4.png");

        // Initialize the barcode generator for MaxiCode with sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode Mode4"))
        {
            // Set the X-dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 15;

            // Configure MaxiCode to use Mode 4 (full data, 2D)
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
// Title: Generate ITF6 barcode and save as PNG
// Description: Demonstrates creating an ITF6 barcode with custom dimensions and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to configure barcode parameters such as XDimension and BarHeight using the BarcodeGenerator class. Typical use cases include generating machine-readable ITF6 barcodes for packaging or inventory systems. Developers often need to customize size and export formats, which this snippet illustrates.
// Prompt: Produce an ITF6 barcode, set XDimension 3, BarHeight 65, and export PNG.
// Tags: itf6, barcode, generation, xdimension, barheight, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF6 barcode with specific dimensions and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures size, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6.png");

        // Initialize barcode generator for ITF6 symbology with the data "123456"
        var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456");

        // Set the X-dimension (module width) to 3 points
        generator.Parameters.Barcode.XDimension.Point = 3f;

        // Set the barcode bar height to 65 points
        generator.Parameters.Barcode.BarHeight.Point = 65f;

        // Save the generated barcode as a PNG image
        generator.Save(outputPath, BarCodeImageFormat.Png);

        // Inform the user where the file was saved
        Console.WriteLine($"ITF6 barcode saved to: {outputPath}");
    }
}
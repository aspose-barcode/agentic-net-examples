// Title: Generate Code128 barcode with custom X-dimension and resolution, save as PNG
// Description: Demonstrates how to create a Code128 barcode, set the X-dimension to 24 points, adjust the image resolution to 150 dpi, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and generation parameters such as XDimension and Resolution. Developers commonly need to customize barcode size and image quality for printing or digital display, and this snippet shows the typical steps for configuring these settings and exporting to a PNG image.
// Prompt: Instantiate generator, set XDimension.Point to 24, adjust resolution to 150 dpi, save PNG.
// Tags: barcode, code128, xdimension, resolution, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom dimensions and resolution, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the X-dimension (module width) to 24 points.
            generator.Parameters.Barcode.XDimension.Point = 24f;

            // Adjust the image resolution to 150 DPI.
            generator.Parameters.Resolution = 150f;

            // Save the generated barcode as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
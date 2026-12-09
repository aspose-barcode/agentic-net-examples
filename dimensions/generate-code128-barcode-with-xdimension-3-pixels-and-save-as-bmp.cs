// Title: Generate Code128 barcode with custom XDimension and save as BMP
// Description: Demonstrates creating a Code128 barcode, setting the X-dimension to 3 pixels, and saving the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include generating machine-readable labels for inventory, shipping, or product identification, where developers need to customize size and output format. The snippet shows the essential steps—instantiating BarcodeGenerator, adjusting Parameters, and saving the result—common across many barcode generation scenarios.
// Prompt: Generate a Code128 barcode with XDimension 3 pixels and save as BMP.
// Tags: code128, xdimension, bmp, barcode generation, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a custom X-dimension and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.bmp");

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the X-dimension (module width) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
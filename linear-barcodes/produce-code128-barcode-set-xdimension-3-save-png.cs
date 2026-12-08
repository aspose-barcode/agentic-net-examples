// Title: Generate a Code128 barcode with custom X-dimension and save as PNG
// Description: Demonstrates creating a Code128 barcode, setting the X-dimension to 3 points, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include generating barcodes for product labeling, inventory tracking, and shipping. Developers often need to customize size, symbology, and output format when integrating barcode creation into .NET applications.
// Prompt: Produce a Code128 barcode, set XDimension 3, save PNG.
// Tags: code128, xdimension, png, barcode generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a specific X-dimension and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the output PNG
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X-dimension (module width) to 3 points
            generator.Parameters.Barcode.XDimension.Point = 3f;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Code128 barcode saved to: {outputPath}");
    }
}
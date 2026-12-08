// Title: Generate Code128 Barcode and Save as PNG
// Description: Demonstrates creating a Code128 barcode, configuring its dimensions, and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce barcodes. Typical use cases include creating product labels, shipping tags, or inventory codes. Developers often need to set visual properties such as XDimension and BarHeight before exporting the barcode to common image formats like PNG, JPEG, or BMP.
// Prompt: Create a Code128 barcode, set XDimension to 2 pixels, BarHeight to 60, save PNG.
// Tags: code128, barcode generation, xdimension, barheight, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, customizes its size, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the barcode bar height to 60 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 60f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
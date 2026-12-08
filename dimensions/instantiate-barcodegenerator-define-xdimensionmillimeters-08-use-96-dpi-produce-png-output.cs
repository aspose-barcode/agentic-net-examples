// Title: Generate Code128 Barcode PNG with Custom X-Dimension and DPI
// Description: Demonstrates how to create a Code128 barcode, set the X-dimension to 0.8 mm, configure a 96 dpi resolution, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce raster barcode images. Developers often need to customize barcode size, resolution, and output format for printing or digital display, and this snippet shows the typical steps for such tasks.
// Prompt: Instantiate BarcodeGenerator, define XDimension.Millimeters 0.8, use 96 dpi, produce PNG output.
// Tags: code128, barcode generation, png, x-dimension, resolution, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode image with specific dimensions and resolution.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "barcode.png";

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X-dimension (module width) to 0.8 millimeters.
            generator.Parameters.Barcode.XDimension.Millimeters = 0.8f;

            // Configure the image resolution to 96 DPI.
            generator.Parameters.Resolution = 96f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
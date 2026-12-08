// Title: Generate Code128 Barcode with Custom X-Dimension and Save as PNG
// Description: Demonstrates how to set the X-dimension of a Code128 barcode to 4 pixels, generate the barcode image, and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class and its Parameters.Barcode.XDimension property to control module size. Typical use cases include creating high-resolution barcodes for printing or embedding in documents, where precise control over barcode dimensions is required. Developers often need to adjust X-dimension to meet scanner specifications or visual design guidelines.
// Prompt: Set Parameters.Barcode.XDimension.Pixels to 4, generate the barcode, and save as PNG.
// Tags: code128, x-dimension, barcode generation, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a custom X-dimension
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDirectory);

        // Build the full path for the PNG file.
        string outputPath = Path.Combine(outputDirectory, "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
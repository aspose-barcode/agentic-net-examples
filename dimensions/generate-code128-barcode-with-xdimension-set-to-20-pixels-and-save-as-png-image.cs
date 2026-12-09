// Title: Generate Code128 Barcode with Custom XDimension and Save as PNG
// Description: This example creates a Code128 barcode, sets the XDimension to 20 pixels, and saves the result as a PNG image.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers the BarcodeGenerator class, setting barcode parameters such as XDimension, and exporting to common image formats. Developers working on inventory, shipping labels, or product identification often need to programmatically create Code128 barcodes and customize their size for printing.
// Prompt: Generate a Code128 barcode with XDimension set to 20 pixels and save as PNG image.
// Tags: code128, barcode, xdimension, png, aspose.barcode, generation, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a specific XDimension and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the XDimension (module width) to 20 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 20f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
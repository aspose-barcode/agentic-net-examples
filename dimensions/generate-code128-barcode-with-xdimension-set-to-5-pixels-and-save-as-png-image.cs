// Title: Generate Code128 barcode with custom XDimension and save as PNG
// Description: This example creates a Code128 barcode, sets the XDimension to 5 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode parameters such as XDimension, selecting EncodeTypes, and exporting to common image formats like PNG. Developers creating product labels, inventory tags, or shipping documents often need to programmatically generate barcodes with precise sizing and format requirements.
// Prompt: Generate a Code128 barcode with XDimension set to 5 pixels and save as PNG image.
// Tags: code128, barcode, generation, xdimension, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a specific XDimension and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the BarcodeGenerator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the XDimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
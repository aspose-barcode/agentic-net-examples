// Title: Generate Code128 barcode PNG with custom XDimension in millimeters
// Description: This example creates a Code128 barcode, sets the X-dimension to 3 mm, and saves it as a PNG file using the default 96 dpi resolution.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode parameters such as XDimension, selecting a symbology (EncodeTypes), and exporting the result to an image format (BarCodeImageFormat). Typical use cases include creating labels, inventory tags, and shipping marks where precise barcode sizing is required. Developers often need to adjust dimensions, resolution, and output format to meet printing specifications.
// Prompt: Generate barcode using XDimension.Millimeters 3, default 96 dpi, and write PNG to disk.
// Tags: code128, barcode generation, png, xdimension, millimeters, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, configures its X-dimension,
/// and saves the result as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the X-dimension (module width) to 3 millimeters.
            generator.Parameters.Barcode.XDimension.Millimeters = 3f;

            // Save the generated barcode as a PNG image using the default 96 DPI.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
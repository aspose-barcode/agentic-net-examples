// Title: Generate Code128 barcode with custom XDimension and save as PNG
// Description: This example creates a Code128 barcode, sets the X-dimension to 2.5 mm, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode parameters such as XDimension, selecting a symbology (EncodeTypes), and exporting to common image formats (BarCodeImageFormat). Ideal for developers needing to create barcodes for product labeling, inventory tracking, or mobile scanning applications.
// Prompt: Create a barcode with XDimension.Millimeters set to 2.5 and save it as PNG.
// Tags: code128, xdimension, png, barcode generation, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a specific X-dimension
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the X-dimension (module width) to 2.5 millimeters.
            generator.Parameters.Barcode.XDimension.Millimeters = 2.5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
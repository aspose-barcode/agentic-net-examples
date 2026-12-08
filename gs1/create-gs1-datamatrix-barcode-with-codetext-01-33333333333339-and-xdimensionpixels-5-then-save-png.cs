// Title: Generate GS1 DataMatrix barcode and save as PNG
// Description: Demonstrates creating a GS1 DataMatrix barcode with a specific GS1 Application Identifier and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.GS1DataMatrix. It covers setting barcode parameters such as XDimension, and exporting the result to common image formats. Developers working with product identification, inventory, or logistics often need to generate GS1 DataMatrix symbols for packaging and scanning solutions.
// Prompt: Create a GS1 DataMatrix barcode with CodeText "(01)33333333333339" and XDimension.Pixels 5, then save PNG.
// Tags: gs1, datamatrix, barcode, generation, png, aspose.barcode, xdimension, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1datamatrix.png");

        // Initialize the barcode generator with GS1 DataMatrix symbology and the required GS1 code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)33333333333339"))
        {
            // Set the module size (XDimension) to 5 pixels to control the barcode's visual density.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image for user confirmation.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
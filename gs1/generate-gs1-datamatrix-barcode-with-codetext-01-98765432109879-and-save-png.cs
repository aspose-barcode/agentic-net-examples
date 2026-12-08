// Title: Generate GS1 DataMatrix barcode and save as PNG
// Description: Demonstrates creating a GS1 DataMatrix barcode with a specific GS1 Application Identifier and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1DataMatrix. Developers commonly generate GS1 DataMatrix codes for product identification and supply chain tracking, adjusting parameters like module size before exporting to common image formats such as PNG.
// Prompt: Generate a GS1 DataMatrix barcode with CodeText "(01)98765432109879" and save PNG.
// Tags: datamatrix, gs1, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 DataMatrix barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its appearance, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1_datamatrix.png");

        // Initialize the barcode generator with GS1 DataMatrix symbology and the required GS1 code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)98765432109879"))
        {
            // Optional: adjust the module (pixel) size for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}
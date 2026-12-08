// Title: Generate GS1 DataMatrix barcode and save as PNG
// Description: Creates a GS1 DataMatrix barcode with specified GS1 Application Identifiers and saves it as a PNG image file.
// Category-Description: This example demonstrates the Aspose.BarCode generation API for creating GS1 DataMatrix symbols. It uses the BarcodeGenerator class with EncodeTypes.GS1DataMatrix, configures the XDimension in pixels, and saves the result in PNG format. Typical scenarios include encoding product identifiers, batch numbers, or other GS1 data for labeling and tracking. Developers often need to adjust size, format, and symbology settings when integrating barcode creation into .NET applications.
// Prompt: Generate a GS1 DataMatrix barcode with CodeText "(01)88888888888884(10)LOT9" and XDimension.Pixels 6, then save PNG.
// Tags: gs1, datamatrix, barcode, generation, png, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 DataMatrix barcode and saving it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its size, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1datamatrix.png");

        // Initialize the barcode generator with GS1 DataMatrix symbology and the required GS1 data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)88888888888884(10)LOT9"))
        {
            // Set the module size (X dimension) to 6 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}
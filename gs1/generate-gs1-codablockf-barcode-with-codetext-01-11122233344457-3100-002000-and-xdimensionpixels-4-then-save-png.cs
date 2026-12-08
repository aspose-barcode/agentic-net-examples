// Title: Generate GS1 Codablock-F barcode and save as PNG
// Description: Demonstrates creating a GS1 Codablock-F barcode with a specific GS1 Application Identifier string, setting the X-dimension in pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1CodablockF. Typical use cases include encoding GS1 data for product identification and logistics, where developers need to control barcode dimensions and export images in common formats like PNG.
// Prompt: Generate GS1 Codablock-F barcode with CodeText "(01)11122233344457(3100)002000" and XDimension.Pixels 4, then save PNG.
// Tags: gs1codablockf, barcode generation, png output, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Codablock-F barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CodablockF.png");

        // Initialize the barcode generator with the GS1 Codablock-F symbology and the required GS1 data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CodablockF, "(01)11122233344457(3100)002000"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to " + outputPath);
    }
}
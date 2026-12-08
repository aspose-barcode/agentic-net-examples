// Title: Generate GS1 Code128 Barcode and Save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode with a specific code text and X-dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1Code128. Typical use cases include generating GS1-128 barcodes for product identification, inventory, and logistics. Developers often need to set barcode parameters such as XDimension and export the image in common formats like PNG.
// Prompt: Create a GS1 Code128 barcode with CodeText "(01)12312312312319" and XDimension.Pixels 2, then save PNG.
// Tags: gs1code128, barcode generation, png output, xdimension, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code128 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1code128.png");

        // The GS1 Code128 data to encode; includes the Application Identifier (01) for GTIN.
        string codeText = "(01)12312312312319";

        // Create a BarcodeGenerator for GS1 Code128 with the specified code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for higher resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image as a PNG file at the defined path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
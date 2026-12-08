// Title: Create GS1 Codablock-F barcode and save as PNG
// Description: Demonstrates generating a GS1 Codablock-F barcode with a specific GS1 Application Identifier and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1CodablockF. Typical use cases include creating GS1-compliant barcodes for product identification and supply chain labeling. Developers often need to configure dimensions, aspect ratios, and export formats when generating barcodes programmatically.
// Prompt: Create a GS1 Codablock-F barcode with CodeText "(01)11111111111113" and save PNG.
// Tags: gs1,codablock-f,barcode,generation,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a GS1 Codablock-F barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1CodablockF.png");

        // Initialize the barcode generator with the GS1 Codablock-F symbology and the required code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CodablockF, "(01)11111111111113"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure the aspect ratio for the Codablock-F barcode
            generator.Parameters.Barcode.Codablock.AspectRatio = 15;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine("Barcode saved to " + outputPath);
    }
}
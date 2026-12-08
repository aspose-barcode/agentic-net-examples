// Title: Generate GS1 Code128 barcode and save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode with a specific code text and X-dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1Code128. Developers commonly need to generate GS1-compliant barcodes for product identification, adjusting parameters such as XDimension for size control, and exporting to common image formats like PNG.
// Prompt: Create a GS1 Code128 barcode with CodeText "(01)22222222222226" and XDimension.Pixels 9, then save PNG.
// Tags: gs1code128, barcode generation, png output, xdimension, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating GS1 Code128 barcode generation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it as PNG, and writes the output path to console.
    /// </summary>
    static void Main(string[] args)
    {
        // Build the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "gs1code128.png");

        // GS1 Code128 barcode data (including Application Identifier 01)
        string codeText = "(01)22222222222226";

        // Initialize the barcode generator with GS1 Code128 symbology and the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
        {
            // Set the X-dimension (module width) to 9 pixels for desired barcode size
            generator.Parameters.Barcode.XDimension.Pixels = 9;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
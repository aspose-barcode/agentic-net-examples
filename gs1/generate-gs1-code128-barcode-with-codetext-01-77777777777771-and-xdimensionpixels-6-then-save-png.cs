// Title: Generate GS1 Code128 barcode and save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode with a specific code text and X-dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1Code128. Developers commonly need to generate GS1‑compliant barcodes for product identification, adjusting parameters such as XDimension for size control, and exporting the result to common image formats like PNG.
// Prompt: Generate a GS1 Code128 barcode with CodeText "(01)77777777777771" and XDimension.Pixels 6, then save PNG.
// Tags: gs1code128, barcode generation, png output, xdimension, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Code128 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode with specified parameters and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "gs1code128.png";

        // Initialize the barcode generator with GS1 Code128 symbology and the required code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)77777777777771"))
        {
            // Set the X-dimension (module width) to 6 pixels for the desired barcode size.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
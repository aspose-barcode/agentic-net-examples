// Title: Generate Patch VI barcode and save as PNG
// Description: Demonstrates creating a Patch Code (Patch VI) barcode using Aspose.BarCode and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.PatchCode to produce a barcode image. Typical use cases include generating product identification or inventory tags where Patch Code symbology is required. Developers often need to create barcode images in various formats and save them to files for later use.
// Prompt: Generate Patch VI barcode as separate PNG image using default settings and save to PatchVI.png.
// Tags: patchcode, barcode generation, png, aspose.barcode, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Patch VI barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator for PatchCode, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        const string outputFile = "PatchVI.png";

        // Initialize the generator with PatchCode symbology and the data "Patch VI"
        using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch VI"))
        {
            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}
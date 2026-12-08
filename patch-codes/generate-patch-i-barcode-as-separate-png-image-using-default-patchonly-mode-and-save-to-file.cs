// Title: Generate Patch I barcode and save as PNG
// Description: Demonstrates creating a Patch Code (Patch I) barcode using Aspose.BarCode and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.PatchCode to produce barcodes. Typical use cases include generating inventory tags, product identifiers, or security markings where Patch Code symbology is required. Developers often need to configure encoding type, set data, and export the barcode image in common formats such as PNG, JPEG, or BMP.
// Prompt: Generate a Patch I barcode as separate PNG image using default PatchOnly mode and save to file.
// Tags: patchcode, barcode generation, png, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Patch I barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator for PatchCode, saves the image, and reports the result.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "PatchCodeI.png");

        try
        {
            // Initialize generator with PatchCode symbology and data "Patch I"
            using (var generator = new BarcodeGenerator(EncodeTypes.PatchCode, "Patch I"))
            {
                // Save barcode image as PNG using default PatchOnly mode
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform user of successful save
            Console.WriteLine($"Patch I barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}
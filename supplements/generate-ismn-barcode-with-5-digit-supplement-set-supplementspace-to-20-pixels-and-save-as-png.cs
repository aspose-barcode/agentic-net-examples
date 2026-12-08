// Title: Generate ISMN barcode with supplement and save as PNG
// Description: Creates an ISMN barcode, adds a 5‑digit supplement, sets the supplement spacing to 20 pixels, and saves the image as a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate barcodes, specifically the ISMN symbology. It covers configuring barcode parameters such as supplement data and spacing, and saving the result in a common image format. Developers working with product identification, publishing, or inventory systems often need to create ISMN codes programmatically using the BarcodeGenerator, EncodeTypes, and related parameter classes.
// Prompt: Generate an ISMN barcode with a 5‑digit supplement, set SupplementSpace to 20 pixels, and save as PNG.
// Tags: ismn, barcode, supplement, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ISMN barcode with a 5‑digit supplement,
/// configuring supplement spacing, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies settings,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "IsmnBarcode.png");

        // Ensure the target directory exists.
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Initialize the barcode generator for ISMN with the base data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ISMN, "9790123456789"))
        {
            // Assign a 5‑digit supplement to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Set the spacing between the main barcode and the supplement to 20 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 20f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"ISMN barcode saved to: {outputPath}");
    }
}
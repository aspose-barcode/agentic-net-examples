// Title: Generate EAN‑8 Barcode with 2‑Digit Supplement and Save as PNG
// Description: Demonstrates creating an EAN‑8 barcode, adding a two‑digit supplement, and saving the result as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as supplements and automatic sizing. It uses the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce common 1D symbologies. Developers often need to generate barcodes for product labeling, inventory, or POS systems, and this snippet shows the typical steps for creating and exporting a barcode image.
// Prompt: Generate an EAN‑8 barcode with default XDimension, add 2‑digit supplement, keep automatic size, and save as PNG.
// Tags: ean-8, supplement, png, barcode generation, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an EAN‑8 barcode with a 2‑digit supplement
/// and saves it as a PNG file using the Aspose.BarCode library.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, applies the supplement, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "EAN8_With_Supplement.png");

        // Initialize the barcode generator for EAN‑8 with the base data "12345670".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.EAN8, "12345670"))
        {
            // Add a 2‑digit supplement ("12") to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Save the generated barcode as a PNG image; size is calculated automatically.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
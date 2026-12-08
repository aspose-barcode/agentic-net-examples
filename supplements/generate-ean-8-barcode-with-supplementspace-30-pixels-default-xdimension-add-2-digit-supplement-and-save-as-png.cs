// Title: Generate EAN‑8 Barcode with 2‑Digit Supplement and Custom Supplement Space
// Description: This example creates an EAN‑8 barcode, adds a two‑digit supplement, sets a 30‑pixel supplement spacing, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation for EAN‑8 symbology with supplemental data. Shows how to configure BarcodeGenerator, set supplement properties, and export to PNG. Useful for developers needing to produce compact retail barcodes with additional information such as price or batch numbers.
// Prompt: Generate an EAN‑8 barcode with SupplementSpace 30 pixels, default XDimension, add 2‑digit supplement, and save as PNG.
// Tags: ean-8, supplement, barcode generation, png, aspose.barcode, c#
using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN‑8 barcode with a 2‑digit supplement,
/// applies a 30‑pixel supplement space, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "EAN8WithSupplement.png");

        // Initialize the barcode generator for EAN‑8 symbology with the main data "1234567".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.EAN8, "1234567"))
        {
            // Set the 2‑digit supplement data.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Configure the space between the main barcode and the supplement (30 pixels).
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 30f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"EAN‑8 barcode with supplement saved to: {outputPath}");
    }
}
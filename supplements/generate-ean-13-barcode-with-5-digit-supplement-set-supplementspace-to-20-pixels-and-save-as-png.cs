// Title: Generate EAN‑13 barcode with 5‑digit supplement and custom spacing
// Description: Demonstrates creating an EAN‑13 barcode, adding a 5‑digit supplemental code, adjusting the supplement spacing, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as X‑Dimension, supplemental data, and spacing using the BarcodeGenerator class. Typical use cases include product labeling, retail inventory, and packaging where EAN‑13 barcodes with supplements are required. Developers often need to customize visual aspects and export formats for integration into applications.
// Prompt: Generate an EAN‑13 barcode with a 5‑digit supplement, set SupplementSpace to 20 pixels, and save as PNG.
// Tags: ean13, supplement, barcode generation, png, aspose.barcode, xdimension, supplementspace

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an EAN‑13 barcode with a 5‑digit supplemental code,
/// sets the supplement spacing to 20 pixels, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "EAN13_Supplement5.png");

        // Initialize the barcode generator with EAN‑13 symbology and the main 13‑digit data.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Set the narrow bar width (X‑Dimension) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Define a 5‑digit supplemental code to be displayed alongside the main barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Set the space between the main barcode and the supplemental code to 20 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 20;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
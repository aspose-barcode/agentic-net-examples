// Title: Generate ISSN barcode with supplement and custom XDimension
// Description: Demonstrates creating an ISSN barcode with a two‑digit supplement, setting the X‑dimension to 5 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and supplement data using the BarcodeGenerator class. Typical use cases include producing printable ISSN barcodes for publications with additional supplement numbers. Developers often need to customize size, add supplements, and export to common image formats like PNG.
// Prompt: Generate an ISSN barcode with a 2‑digit supplement, set XDimension to 5 pixels, and save as PNG.
// Tags: issn, supplement, xdimension, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ISSN barcode with a supplement,
/// configures the X‑dimension, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ISSN_Supplement.png");

        // Create a BarcodeGenerator for the ISSN symbology with the base data "12345678".
        using (var generator = new BarcodeGenerator(EncodeTypes.ISSN, "12345678"))
        {
            // Set the X‑dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Add a two‑digit supplement ("12") to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
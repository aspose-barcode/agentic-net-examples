// Title: Generate ISSN barcode with supplement and custom XDimension
// Description: This example creates an ISSN barcode, sets the X‑dimension to 5 pixels, adds a two‑digit supplement, keeps automatic sizing, and saves the result as a PNG file.
// Category-Description: Demonstrates barcode generation using Aspose.BarCode for .NET, focusing on configuring barcode parameters such as X‑dimension and supplement data. Typical use cases include creating printable identifiers for publications where ISSN codes with supplements are required. Developers often use the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce images in various formats.
// Prompt: Generate an ISSN barcode with XDimension 5 pixels, add 2‑digit supplement, keep automatic size, and save as PNG.
// Tags: issn, barcode, generation, xdimension, supplement, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ISSN barcode with a 2‑digit supplement,
/// custom X‑dimension, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ISSN_Supplement.png");

        // Initialize the barcode generator for ISSN symbology with the base data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ISSN, "1234-5678"))
        {
            // Set the X‑dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Add a two‑digit supplement to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Save the generated barcode image as PNG, preserving automatic sizing.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
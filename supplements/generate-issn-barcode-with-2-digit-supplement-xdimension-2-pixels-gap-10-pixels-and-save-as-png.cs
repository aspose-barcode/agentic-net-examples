// Title: Generate ISSN barcode with supplement and custom dimensions
// Description: Demonstrates creating an ISSN barcode with a two‑digit supplement, setting X‑dimension to 2 pixels, supplement gap to 10 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension, supplement data, and spacing using the BarcodeGenerator class. Typical use cases include producing ISSN barcodes for periodicals with supplemental issue numbers, where precise sizing and spacing are required. Developers often need to customize these settings to meet printing specifications and integrate barcode images into documents or web applications.
// Prompt: Generate an ISSN barcode with a 2‑digit supplement, XDimension 2 pixels, gap 10 pixels, and save as PNG.
// Tags: issn, supplement, xdimension, spacing, png, generation, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ISSN barcode with a two‑digit supplement,
/// custom X‑dimension, and supplement spacing, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ISSN_Supplement.png");

        // Initialize the barcode generator for ISSN symbology with the base data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ISSN, "12345678"))
        {
            // Set the X dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Add a two‑digit supplement to the barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Define the gap between the main barcode and the supplement as 10 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 10f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
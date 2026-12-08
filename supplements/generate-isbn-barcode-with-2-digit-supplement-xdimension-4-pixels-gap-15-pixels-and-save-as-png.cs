// Title: Generate ISBN barcode with 2‑digit supplement and custom dimensions
// Description: Demonstrates creating an ISBN barcode with a two‑digit supplement, setting X‑dimension to 4 pixels, supplement gap to 15 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension, supplement data, and spacing using the BarcodeGenerator and its Parameters API. Typical use cases include generating printable ISBN barcodes for books with supplemental information. Developers often need to customize size and layout for integration into publishing workflows.
// Prompt: Generate an ISBN barcode with a 2‑digit supplement, XDimension 4 pixels, gap 15 pixels, and save as PNG.
// Tags: isbn, supplement, xdimension, spacing, png, generation, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ISBN barcode with a 2‑digit supplement,
/// custom X‑dimension and supplement spacing, and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ISBN_Supplement.png");

        // Initialize the barcode generator for ISBN symbology with the base data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ISBN, "9780306406157"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Add a 2-digit supplement to the ISBN barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Define the gap between the main barcode and the supplement as 15 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 15;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
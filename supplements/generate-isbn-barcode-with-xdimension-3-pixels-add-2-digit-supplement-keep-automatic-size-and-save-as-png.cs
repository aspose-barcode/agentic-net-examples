// Title: Generate ISBN Barcode with 2‑digit Supplement and Custom XDimension
// Description: Demonstrates how to create an ISBN barcode, set the X‑dimension to 3 pixels, add a two‑digit supplement, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings. Typical scenarios include creating product or publication barcodes with custom sizing and supplemental data. Developers often need to adjust visual properties like XDimension and attach supplements before exporting to common image formats.
// Prompt: Generate an ISBN barcode with XDimension 3 pixels, add 2‑digit supplement, keep automatic size, and save as PNG.
// Tags: isbn, barcode, xdimension, supplement, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ISBN barcode with a 2‑digit supplement,
/// custom X‑dimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine output directory relative to the current working folder
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir); // Ensure the directory exists

        // Full path for the generated PNG image
        string outputPath = Path.Combine(outputDir, "ISBN_With_Supplement.png");

        // ISBN main code (13 digits, example)
        string isbnCode = "9780306406157";

        // Initialize the barcode generator for ISBN symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.ISBN, isbnCode))
        {
            // Set the XDimension (module width) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Attach a 2‑digit supplement to the barcode
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
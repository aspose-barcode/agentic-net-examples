// Title: Generate ISBN barcode with 2‑digit supplement and custom XDimension
// Description: Demonstrates creating an ISBN‑13 barcode with a two‑digit supplement, configuring the X‑dimension to 4 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to use the BarcodeGenerator class to encode ISBN symbology, apply supplemental data, and adjust rendering parameters such as XDimension. Typical use cases include printing book identifiers with supplements for libraries or retail. Developers often need to customize size, add supplements, and export to common image formats.
// Prompt: Generate an ISBN barcode with a 2‑digit supplement, set XDimension to 4 pixels, and save as PNG.
// Tags: isbn, supplement, xdimension, png, generation, aspose.barcode, barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating an ISBN barcode with a 2‑digit supplement,
/// setting the X‑dimension, and saving as a PNG file.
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
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "isbn_supplement.png");

        // Initialize the barcode generator for ISBN symbology with the base data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ISBN, "9780306406157"))
        {
            // Set the X‑dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Add a 2‑digit supplement to the ISBN barcode.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
// Title: Generate ISBN barcode with 2‑digit supplement and custom supplement space
// Description: This example creates an ISBN‑13 barcode, adds a two‑digit supplement, sets a 15‑pixel supplement space, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with supplemental data. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce an ISBN barcode, configure a numeric supplement, adjust the supplement spacing, and export the image. Ideal for developers needing to create barcodes with additional information such as issue numbers or check digits.
// Prompt: Generate an ISBN barcode with SupplementSpace 15 pixels, default XDimension, add 2‑digit supplement, and save as PNG.
// Tags: isbn, supplement, barcode, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Illustrates how to generate an ISBN barcode with a numeric supplement,
/// customize the supplement spacing, and save the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures the barcode,
    /// and writes the generated image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working folder.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "isbn_supplement.png");

        // Initialize the barcode generator for ISBN-13 with the main data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.ISBN, "9780306406157"))
        {
            // Add a two‑digit numeric supplement.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Set the space between the main barcode and the supplement to 15 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 15f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
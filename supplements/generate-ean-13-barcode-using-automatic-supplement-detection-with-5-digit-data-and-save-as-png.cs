// Title: Generate EAN‑13 barcode with 5‑digit supplement and save as PNG
// Description: Demonstrates creating an EAN‑13 barcode, automatically detecting a 5‑digit supplement, and exporting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.EAN13, configure barcode dimensions, and add supplement data. Typical use cases include retail product labeling and inventory systems where EAN‑13 codes with optional supplements are required. Developers often need to customize barcode appearance and output format, making this a common reference for barcode creation tasks.
// Prompt: Generate an EAN‑13 barcode using automatic supplement detection with 5‑digit data, and save as PNG.
// Tags: ean13, supplement, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN‑13 barcode with a 5‑digit supplement and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, configures the barcode generator, and writes the image file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine output directory relative to current working directory and ensure it exists.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDirectory);

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDirectory, "EAN13_With_Supplement5.png");

        // Initialize the generator for EAN‑13 with the main data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Provide a 5‑digit supplement; the API automatically detects the supplement length.
            generator.Parameters.Barcode.Supplement.SupplementData = "12345";

            // Save the barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"EAN‑13 barcode with 5‑digit supplement saved to: {outputPath}");
    }
}
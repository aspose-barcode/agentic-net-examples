// Title: Generate EAN-13 barcode with 2-digit supplement and custom XDimension
// Description: This example creates an EAN‑13 barcode, adds a two‑digit supplement, sets the X‑dimension to 2 pixels, and saves the result as a PNG image.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers the BarcodeGenerator class, setting barcode parameters such as XDimension and supplement data, and exporting to common image formats. Developers working with product labeling, inventory systems, or retail applications often need to generate EAN‑13 barcodes with supplements and control module size for printing quality.
// Prompt: Generate an EAN‑13 barcode with a 2‑digit supplement, set XDimension to 2 pixels, and save as PNG.
// Tags: ean13, supplement, xdimension, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an EAN‑13 barcode with a 2‑digit supplement,
/// configuring the X‑dimension, and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures the barcode,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define and create the output directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "Ean13_Supplement2.png");

        // Initialize the barcode generator for EAN‑13 with the main data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Add a 2‑digit supplement to the barcode.
            gen.Parameters.Barcode.Supplement.SupplementData = "12";

            // Save the barcode image as PNG.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
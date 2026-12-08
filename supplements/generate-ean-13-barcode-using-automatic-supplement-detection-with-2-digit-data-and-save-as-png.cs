// Title: Generate EAN‑13 Barcode with 2‑Digit Supplement and Save as PNG
// Description: Demonstrates how to create an EAN‑13 barcode, automatically add a 2‑digit supplement, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and barcode parameters to produce product barcodes. Typical scenarios include creating retail labels, inventory tags, and packaging barcodes where supplemental data (EAN‑2/EAN‑5) is required. Developers often need to configure dimensions, add supplements, and export images in various formats.
// Prompt: Generate an EAN‑13 barcode using automatic supplement detection with 2‑digit data, and save as PNG.
// Tags: ean13, supplement, png, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an EAN‑13 barcode with a 2‑digit supplement
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working folder.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if necessary.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "Ean13WithSupplement.png");

        // Initialize the barcode generator for EAN‑13 with the main data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            // Optional: set the module (X) dimension in pixels for finer control over size.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Provide 2‑digit supplement data; the library automatically selects EAN‑2.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
// Title: Generate UPC-A barcode with 2-digit supplement and custom XDimension
// Description: This example creates a UPC‑A barcode, adds a two‑digit supplement, sets the module width (XDimension) to 3 pixels, and saves the result as a PNG image.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers the use of BarcodeGenerator, setting barcode parameters such as XDimension and supplement data, and exporting to common image formats. Developers working with product labeling, inventory systems, or any scenario requiring UPC‑A barcodes can use this pattern to customize barcode appearance and output.
// Prompt: Generate a UPC‑A barcode with a 2‑digit supplement, set XDimension to 3 pixels, and save as PNG.
// Tags: upc-a, supplement, xdimension, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a UPC‑A barcode with a 2‑digit supplement,
/// configures the XDimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "UPC_A_With_Supplement.png");

        // Initialize the barcode generator with UPC‑A symbology and the main data string
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.UPCA, "123456789012"))
        {
            // Set the module width (XDimension) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Add a 2‑digit supplement to the barcode
            generator.Parameters.Barcode.Supplement.SupplementData = "34";

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
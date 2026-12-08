// Title: Generate UPC‑A Barcode with 2‑Digit Supplement and Custom Dimensions
// Description: This example creates a UPC‑A barcode, adds a two‑digit supplemental code, sets the X‑dimension to 4 pixels and the supplement gap to 20 pixels, then saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the UPC‑A symbology, covering configuration of X‑dimension, supplemental data, and spacing. Uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include retail product labeling and adding supplemental information for magazines. Developers often need to customize size and supplemental elements when generating barcodes programmatically.
// Prompt: Generate a UPC‑A barcode with a 2‑digit supplement, XDimension 4 pixels, gap 20 pixels, and save as PNG.
// Tags: upc-a, barcode generation, supplement, xdimension, png, aspose.barcode, c#
using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides an entry point that generates a UPC‑A barcode with a supplemental code and saves it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Executes the barcode generation process.
    /// </summary>
    static void Main()
    {
        // Define the output directory path.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "UpcA_With_Supplement.png");

        // Initialize the barcode generator for UPC‑A symbology with the main data.
        using (var generator = new BarcodeGenerator(EncodeTypes.UPCA, "123456789012"))
        {
            // Set the X‑dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            // Assign a two‑digit supplemental code.
            generator.Parameters.Barcode.Supplement.SupplementData = "12";
            // Define the gap between the main barcode and the supplement as 20 pixels.
            generator.Parameters.Barcode.Supplement.SupplementSpace.Pixels = 20f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
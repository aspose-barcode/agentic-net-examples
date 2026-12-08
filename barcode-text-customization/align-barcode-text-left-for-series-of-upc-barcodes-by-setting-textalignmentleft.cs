// Title: Align UPC‑A Barcode Text to the Left
// Description: Demonstrates how to generate a series of UPC‑A barcodes with the human‑readable text aligned to the left side of the image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and TextAlignment to control barcode appearance. Developers often need to customize text placement for various symbologies when creating PNG images for inventory or retail applications.
// Prompt: Align barcode text left for a series of UPC‑A barcodes by setting TextAlignment.Left.
// Tags: upc-a, text-alignment, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates multiple UPC‑A barcodes with left‑aligned text and saves them as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, iterates over a set of UPC codes,
    /// generates each barcode with left‑aligned text, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define a collection of UPC‑A codes to be rendered.
        string[] upcCodes = {
            "012345678905",
            "123456789012",
            "036000291452",
            "042100005264",
            "070123456789"
        };

        // Create a unique temporary directory for the generated images.
        string outputDir = Path.Combine(Path.GetTempPath(), "UPCSeries_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        int index = 1;
        // Iterate through each UPC code, generate the barcode, and save it.
        foreach (string code in upcCodes)
        {
            // Initialize the barcode generator for UPC‑A symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.UPCA, code))
            {
                // Align the human‑readable text to the left side of the barcode.
                generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Left;

                // Build the file path for the current barcode image.
                string filePath = Path.Combine(outputDir, $"UPC_{index}.png");

                // Save the barcode as a PNG image.
                generator.Save(filePath, BarCodeImageFormat.Png);

                // Output the location of the saved file.
                Console.WriteLine($"Saved: {filePath}");
            }
            index++;
        }
    }
}
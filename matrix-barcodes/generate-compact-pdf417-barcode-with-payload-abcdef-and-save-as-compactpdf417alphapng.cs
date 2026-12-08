// Title: Generate Compact PDF417 Barcode and Save as PNG
// Description: Demonstrates how to create a compact PDF417 barcode with the payload "ABCDEF" using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce compact PDF417 symbology. Developers commonly generate PDF417 barcodes for encoding large amounts of data in a small space, such as inventory tags or transport labels. The snippet shows setting the Truncate property for compact output and saving the result to a file.
// Prompt: Generate a Compact PDF417 barcode with payload "ABCDEF" and save as CompactPdf417Alpha.png.
// Tags: pdf417, compact, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a compact PDF417 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "CompactPdf417Alpha.png");

        // Initialize the barcode generator with PDF417 symbology and the desired payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "ABCDEF"))
        {
            // Enable compact mode by truncating the barcode (produces a smaller image).
            generator.Parameters.Barcode.Pdf417.Truncate = true;

            // Save the generated barcode as a PNG image to the specified file path.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}
// Title: Generate PDF417 barcode with single-line code text and export to PNG
// Description: This example creates a PDF417 barcode, disables automatic line‑breaks in the encoded text, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat output options. Typical use cases include creating barcodes for packaging, tickets, or inventory where a single uninterrupted code text line is required. Developers often need to adjust barcode parameters such as rows, X‑dimension, and code‑text wrapping to meet specific layout constraints.
// Prompt: Build a barcode, disable line breaks in code text by setting CodeTextParameters.NoWrap to true, then export PNG.
// Tags: pdf417, barcode, generation, nowrap, png, aspose.barcode, code-text

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a PDF417 barcode with no line wrapping in the code text and save it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Ensure the target directory exists
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a barcode generator for PDF417 with a long code text
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Extremely long codetext for one row that would normally wrap"))
        {
            // Set number of rows for PDF417
            generator.Parameters.Barcode.Pdf417.Rows = 12;

            // Set X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Disable automatic line breaks in the code text
            generator.Parameters.Barcode.CodeTextParameters.NoWrap = true;

            // Save the barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
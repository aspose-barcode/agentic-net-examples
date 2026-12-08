// Title: Generate PDF417 barcode in Extended mode and save as PNG
// Description: Demonstrates creating a PDF417 barcode using Aspose.BarCode with Extended encoding and exporting it to a PNG file. The example shows how to supply custom extended codetext and specify the output path.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on PDF417 symbology. It illustrates using the BarcodeGenerator class, setting EncodeTypes.Pdf417, configuring Pdf417EncodeMode.Extended, and saving the result with BarCodeImageFormat.Png. Developers often need to generate high‑density 2‑D barcodes for document encoding, inventory, or data‑matrix applications, and this snippet provides a quick reference for those common tasks.
// Prompt: Generate a PDF417 PNG in Extended mode from supplied valid extended codetext.
// Tags: pdf417, barcode, generation, extended, png, aspose.barcode, encode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PDF417 barcode in Extended mode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts optional command‑line argument for the barcode text.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument is used as the barcode text if provided.</param>
    static void Main(string[] args)
    {
        // Determine the codetext: use the first argument if supplied, otherwise fall back to a sample.
        string codeText;
        if (args.Length > 0 && !string.IsNullOrEmpty(args[0]))
        {
            codeText = args[0];
        }
        else
        {
            // Sample extended codetext: UTF‑8 ECI identifier (\000026) followed by text.
            codeText = @"\000026Hello World";
        }

        // Build the full path for the output PNG file in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417Extended.png");

        // Create a BarcodeGenerator for PDF417 with the specified codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
        {
            // Set the PDF417 encoding mode to Extended to support the full character set.
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Extended;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"PDF417 barcode saved to: {outputFile}");
    }
}
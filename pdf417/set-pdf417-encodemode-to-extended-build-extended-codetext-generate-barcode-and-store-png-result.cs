// Title: Generate PDF417 barcode with Extended encode mode and save as PNG
// Description: Demonstrates how to set PDF417 EncodeMode to Extended, build an extended codetext, generate the barcode, and store the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on PDF417 symbology configuration. It shows usage of BarcodeGenerator, EncodeTypes, and Pdf417EncodeMode to produce barcodes with extended character sets. Developers often need to create PDF417 barcodes that include non‑ASCII characters, requiring the Extended encode mode and proper ECI handling. The snippet illustrates typical steps: preparing codetext, configuring generator parameters, and saving the image.
// Prompt: Set PDF417 EncodeMode to Extended, build extended codetext, generate barcode, and store PNG result.
// Tags: pdf417, extended, encode mode, barcode generation, png, aspose.barcode, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a PDF417 barcode using the Extended encode mode
/// and saves the resulting image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417Extended.png");

        // Build the extended codetext manually.
        // The sequence "\000026" represents the UTF‑8 ECI identifier required for extended mode.
        string extendedCodeText = "\\000026Hello World";

        // Initialize the barcode generator for PDF417 with the prepared codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, extendedCodeText))
        {
            // Configure the generator to use the Extended encode mode.
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Extended;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
    }
}
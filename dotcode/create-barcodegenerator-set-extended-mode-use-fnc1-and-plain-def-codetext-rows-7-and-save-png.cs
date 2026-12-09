// Title: Generate Extended DotCode barcode with FNC1 and save as PNG
// Description: Demonstrates creating a DotCode barcode in Extended mode, adding an FNC1 identifier and plain text "DEF", configuring 7 rows, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator with EncodeTypes.DotCode, DotCodeExtCodetextBuilder, and related parameters. Typical use cases include generating high‑density 2‑D barcodes for inventory, tracking, or data‑matrix applications where extended encoding and function characters are required. Developers often need to customize encode mode, row count, and output format using the Parameters.Barcode.DotCode API.
/// Prompt: Create a BarcodeGenerator, set Extended mode, use FNC1 and plain 'DEF' codetext, rows 7, and save PNG.
/// Tags: dotcode, extended, fnc1, png, aspose.barcode, barcode generation, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an extended DotCode barcode with FNC1 and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode_extended.png");

        // Build the extended codetext: add FNC1 identifier followed by plain text "DEF".
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();
        textBuilder.AddPlainCodetext("DEF");
        string codetext = textBuilder.GetExtendedCodetext();

        // Initialize the barcode generator with DotCode symbology and the prepared codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Set the encode mode to Extended.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Configure the barcode to use 7 rows.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
// Title: Generate Extended DotCode Barcode with FNC1 and Plain Text
// Description: Demonstrates how to create an Extended DotCode barcode that includes an FNC1 identifier and a plain 'G' character, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DotCode-specific parameters such as rows, columns, and encode mode. Developers working with high‑density 2‑D barcodes can reference this pattern for customizing DotCode output for inventory, logistics, or tracking solutions.
// Prompt: Generate an Extended DotCode barcode with FNC1 and plain 'G', rows 41, columns 80, and save PNG.
// Tags: dotcode, extended, fnc1, png, barcode-generation, aspose.barcode

using System;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Extended DotCode barcode containing an FNC1 identifier
/// and a plain 'G' character, then saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Builds the extended codetext, configures the
    /// DotCode parameters, and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Build extended codetext with FNC1 identifier and plain character 'G'
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();   // Insert FNC1 format identifier
        textBuilder.AddPlainCodetext("G");       // Append plain codetext 'G'
        string extendedCodeText = textBuilder.GetExtendedCodetext();

        // Create a barcode generator for DotCode using the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, extendedCodeText))
        {
            // Configure DotCode-specific settings
            generator.Parameters.Barcode.DotCode.Rows = 41;          // Number of rows
            generator.Parameters.Barcode.DotCode.Columns = 80;       // Number of columns
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended; // Use extended mode

            // Define output file path and save the barcode as PNG
            string outputPath = "ExtendedDotCode.png";
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode saved to {outputPath}");
        }
    }
}
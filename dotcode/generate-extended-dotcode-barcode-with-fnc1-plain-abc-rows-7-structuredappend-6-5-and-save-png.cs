// Title: Generate Extended DotCode Barcode with FNC1 and Structured Append
// Description: Demonstrates creating an Extended DotCode barcode that includes an FNC1 identifier, plain text 'ABC', a custom row count, and Structured Append settings, then saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the DotCode symbology with extended mode, FNC1 format identifier, and Structured Append features. It showcases the BarcodeGenerator class, DotCodeEncodeMode, and related parameters for configuring rows, structured append count, and barcode ID. Developers looking to generate complex DotCode barcodes for inventory, logistics, or data encoding can reference this pattern.
// Prompt: Generate an Extended DotCode barcode with FNC1, plain 'ABC', rows 7, StructuredAppend 6/5, and save PNG.
// Tags: dotcode, extended, fnc1, structuredappend, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Extended DotCode barcode with FNC1, plain text, custom rows, and Structured Append, then saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the extended codetext, configures the generator, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Build extended codetext: add FNC1 identifier followed by plain text "ABC"
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();
        textBuilder.AddPlainCodetext("ABC");
        string extendedCodetext = textBuilder.GetExtendedCodetext();

        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        // Create a barcode generator for DotCode using the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, extendedCodetext))
        {
            // Enable extended mode for DotCode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Set the number of rows; columns are calculated automatically
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Configure Structured Append: this is barcode 5 of a total of 6 barcodes
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 6;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 5;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}
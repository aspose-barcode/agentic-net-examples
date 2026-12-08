// Title: Generate Extended DotCode barcode with FNC1 and Structured Append
// Description: Demonstrates creating an Extended DotCode barcode that includes an FNC1 identifier, plain text "PQR", a 9‑column layout, and Structured Append settings, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology and advanced encoding options. It showcases the use of BarcodeGenerator, DotCodeExtCodetextBuilder, and related parameters such as EncodeMode, Columns, and Structured Append. Developers working with high‑density 2‑D barcodes can refer to this pattern for customizing layout and multi‑symbol sequences.
// Prompt: Generate an Extended DotCode barcode with FNC1, plain 'PQR', columns 9, StructuredAppend 12/6, and save PNG.
// Tags: dotcode, extended, fnc1, structuredappend, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of an Extended DotCode barcode with FNC1, plain text, and Structured Append, saved as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures encoding options, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "ExtendedDotCode.png");

        // Build extended codetext with FNC1 and plain text "PQR"
        DotCodeExtCodetextBuilder builder = new DotCodeExtCodetextBuilder();
        builder.AddFNC1FormatIdentifier();          // Insert FNC1 identifier
        builder.AddPlainCodetext("PQR");             // Append plain data
        string extendedCodeText = builder.GetExtendedCodetext();

        // Generate DotCode barcode using the extended codetext
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, extendedCodeText))
        {
            // Set encoding mode to Extended to support FNC1 and plain text
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Define layout: 9 columns (rows are calculated automatically)
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Configure Structured Append: total of 12 barcodes, this is barcode #6
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 12;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 6;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Extended DotCode barcode saved to: {outputPath}");
    }
}
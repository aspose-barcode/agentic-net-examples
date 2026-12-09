// Title: Generate Extended DotCode barcode with FNC1 and Structured Append
// Description: Demonstrates creating an Extended DotCode barcode that includes an FNC1 identifier, plain text "DEF", a 9‑column layout, and Structured Append settings, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology with extended encoding. It showcases key API classes such as BarcodeGenerator, DotCodeExtCodetextBuilder, and DotCodeEncodeMode, illustrating typical use cases like adding FNC1, configuring columns, and using Structured Append for multi‑barcode sequences. Developers looking for barcode creation patterns in .NET will find this useful.
// Prompt: Generate an Extended DotCode barcode with FNC1, plain 'DEF', columns 9, StructuredAppend 7/6, and save PNG.
// Tags: dotcode, extended, png, barcodegenerator, dotcodeextcodetextbuilder

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of an Extended DotCode barcode with FNC1, plain text, column layout, and Structured Append, saved as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the extended codetext, configures the generator, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Prepare output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ExtendedDotCode.png");

        // Build extended codetext: start with FNC1 identifier, then add plain text "DEF"
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();
        textBuilder.AddPlainCodetext("DEF");
        string extendedCodeText = textBuilder.GetExtendedCodetext();

        // Create a barcode generator for DotCode using the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, extendedCodeText))
        {
            // Enable extended encoding mode for DotCode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Set layout to 9 columns (rows are determined automatically)
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Configure Structured Append: total of 7 barcodes, this is the 6th in the sequence
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 7;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 6;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Extended DotCode barcode saved to: {outputPath}");
    }
}
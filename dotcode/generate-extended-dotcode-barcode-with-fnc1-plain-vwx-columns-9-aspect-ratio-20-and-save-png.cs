// Title: Generate Extended DotCode Barcode with FNC1 and Save as PNG
// Description: Demonstrates how to create an Extended DotCode barcode that includes an FNC1 identifier and plain text, configure columns and aspect ratio, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with DotCode symbology, DotCodeExtCodetextBuilder for extended codetext, and parameter settings such as EncodeMode, Columns, and AspectRatio. Developers working with 2D barcodes can learn how to embed FNC1 identifiers, customize layout, and export images in common formats.
// Prompt: Generate an Extended DotCode barcode with FNC1, plain 'VWX', columns 9, aspect ratio 2.0, and save PNG.
// Tags: dotcode, extended, fnc1, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Extended DotCode barcode containing an FNC1 identifier
/// and plain text, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        // Build the extended codetext:
        // 1. Add the FNC1 format identifier.
        // 2. Append the plain text "VWX".
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();
        textBuilder.AddPlainCodetext("VWX");
        string codetext = textBuilder.GetExtendedCodetext();

        // Create a BarcodeGenerator for DotCode using the extended codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Configure DotCode-specific parameters.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended; // Use extended mode.
            generator.Parameters.Barcode.DotCode.Columns = 9;                               // Set number of columns.
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;                        // Set aspect ratio.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
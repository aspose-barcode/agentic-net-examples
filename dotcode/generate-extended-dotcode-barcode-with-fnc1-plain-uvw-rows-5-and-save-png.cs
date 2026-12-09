// Title: Generate Extended DotCode Barcode with FNC1 and Save as PNG
// Description: Demonstrates creating an Extended DotCode barcode that includes an FNC1 identifier and plain text 'UVW', configuring 5 rows, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the DotCode symbology with extended encoding mode. It showcases the DotCodeExtCodetextBuilder for building complex codetext, setting barcode parameters such as EncodeMode and Rows, and saving the barcode with BarcodeGenerator. Developers working with 2‑D barcodes often need to customize encoding modes, row/column settings, and output formats, making this a typical use case for creating printable or displayable DotCode images.
// Prompt: Generate an Extended DotCode barcode with FNC1, plain 'UVW', rows 5, and save PNG.
// Tags: dotcode, extended-encoding, fnc1, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Extended DotCode barcode with FNC1 and plain text, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the extended codetext, configures the barcode generator, and writes the PNG image to disk.
    /// </summary>
    static void Main()
    {
        // Build extended codetext with FNC1 identifier and plain text "UVW"
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();      // Insert FNC1 format identifier
        textBuilder.AddPlainCodetext("UVW");         // Append plain data
        string extendedCodetext = textBuilder.GetExtendedCodetext();

        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeExtended.png");

        // Generate the DotCode barcode using the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, extendedCodetext))
        {
            // Configure barcode to use extended encoding mode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
            // Set the number of rows to 5; columns are automatically selected
            generator.Parameters.Barcode.DotCode.Rows = 5;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Extended DotCode barcode saved to: {outputPath}");
    }
}
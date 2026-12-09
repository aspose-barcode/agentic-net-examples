// Title: Generate Extended DotCode Barcode with FNC1 and Save as PNG
// Description: Demonstrates creating an Extended DotCode barcode that includes an FNC1 identifier and plain text 'XYZ', configuring columns, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the DotCode symbology with extended encoding mode. It showcases the DotCodeExtCodetextBuilder for constructing complex codetext, setting barcode parameters such as EncodeMode and Columns, and exporting the result with BarcodeGenerator. Developers working with high‑density 2‑D barcodes can refer to this pattern for creating custom DotCode symbols in .NET applications.
// Prompt: Generate an Extended DotCode barcode with FNC1, plain 'XYZ', columns 5, and save PNG.
// Tags: dotcode, extended, fnc1, barcode, generation, png, c#, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Extended DotCode barcode containing an FNC1 identifier
/// and plain text, then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        // Build the extended codetext:
        // - Add the FNC1 format identifier.
        // - Append the plain text "XYZ".
        DotCodeExtCodetextBuilder builder = new DotCodeExtCodetextBuilder();
        builder.AddFNC1FormatIdentifier();
        builder.AddPlainCodetext("XYZ");
        string codetext = builder.GetExtendedCodetext();

        // Create a barcode generator for DotCode using the constructed codetext.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Set the encoding mode to Extended and specify the number of columns.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
            generator.Parameters.Barcode.DotCode.Columns = 5;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Extended DotCode barcode saved to: {outputPath}");
    }
}
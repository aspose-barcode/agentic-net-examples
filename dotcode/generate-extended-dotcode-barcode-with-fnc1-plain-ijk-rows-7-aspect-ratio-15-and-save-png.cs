// Title: Generate Extended DotCode Barcode with FNC1 and Save as PNG
// Description: Creates an Extended DotCode barcode containing an FNC1 identifier and plain text 'IJK', configures rows and aspect ratio, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, demonstrating how to use the DotCode symbology with extended encoding. It showcases the DotCodeEncodeMode, DotCodeExtCodetextBuilder, and BarcodeGenerator classes to customize barcode parameters such as rows, aspect ratio, and FNC1 support. Developers often need to generate DotCode barcodes for high‑density data encoding in logistics and inventory systems.
// Prompt: Generate an Extended DotCode barcode with FNC1, plain 'IJK', rows 7, aspect ratio 1.5, and save PNG.
// Tags: dotcode, extended, fnc1, png, barcodegenerator, dotcodeextcodetextbuilder, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of an Extended DotCode barcode with FNC1 and plain text,
/// configuring specific rows and aspect ratio, then saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the extended codetext, configures the barcode,
    /// and writes the PNG file to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeExtended.png");

        // Build extended codetext that includes an FNC1 identifier followed by plain text "IJK".
        DotCodeExtCodetextBuilder textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();   // Add the FNC1 format identifier.
        textBuilder.AddPlainCodetext("IJK");      // Append the plain data.
        string codetext = textBuilder.GetExtendedCodetext();

        // Create a barcode generator for the DotCode symbology using the constructed codetext.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Switch encoding mode to Extended to support the constructed codetext.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Set visual parameters: number of rows and the aspect ratio.
            generator.Parameters.Barcode.DotCode.Rows = 7;
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
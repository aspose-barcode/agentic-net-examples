// Title: Generate Extended DotCode barcode with FNC1 and plain text
// Description: Demonstrates creating an Extended DotCode barcode containing an FNC1 identifier and the plain text "XYZ", configuring 7 rows, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the DotCode symbology with extended encoding mode. It shows the use of DotCodeExtCodetextBuilder to build complex codetext, setting barcode parameters such as EncodeMode and Rows, and saving the result with BarcodeGenerator. Developers working with high‑density 2‑D barcodes for GS1 applications often need to embed FNC1 identifiers and customize layout options, making this pattern useful for inventory, logistics, and retail solutions.
// Prompt: Generate an Extended DotCode barcode with FNC1 and plain 'XYZ', rows 7, and save PNG.
// Tags: dotcode, extended, fnc1, plain-text, rows, png, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of an Extended DotCode barcode with FNC1 and plain text, saved as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and saves it to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Build a unique temporary output directory.
        string outputDir = Path.Combine(Path.GetTempPath(), "DotCodeExample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "DotCodeExtended.png");

        // Construct the extended DotCode codetext: FNC1 identifier + plain "XYZ".
        var textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();   // Add the FNC1 (GS1) identifier.
        textBuilder.AddPlainCodetext("XYZ");      // Append the plain data.
        string codetext = textBuilder.GetExtendedCodetext();

        // Generate the barcode with the specified codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Set the barcode to Extended mode and specify 7 rows.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Save the barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}
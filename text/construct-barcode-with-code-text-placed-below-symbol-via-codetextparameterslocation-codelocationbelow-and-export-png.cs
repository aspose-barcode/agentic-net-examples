// Title: Generate Code128 Barcode with Text Below and Save as PNG
// Description: This example creates a Code128 barcode, positions the human‑readable text below the symbol, and saves the result as a PNG image.
// Category-Description: Demonstrates basic Aspose.BarCode generation operations, focusing on barcode symbology selection, code‑text placement, and image export. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed when developers need to create barcodes programmatically and control visual layout for reports, labels, or web content.
// Prompt: Construct a barcode with code text placed below the symbol via CodeTextParameters.Location = CodeLocation.Below, and export PNG.
// Tags: code128, barcode generation, code text placement, png export, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code128 barcode with the code text positioned below the symbol and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates and saves the barcode.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Position the human‑readable code text below the barcode symbol.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
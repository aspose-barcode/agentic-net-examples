// Title: Generate Code128 barcode image without human‑readable text
// Description: Demonstrates how to create a Code128 barcode and hide the code text, saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to control visual aspects of barcodes. Typical scenarios include producing machine‑readable barcodes for packaging or inventory where human‑readable text is unnecessary. Developers often need to disable code text to meet design guidelines or reduce visual clutter.
// Prompt: Create a barcode with ShowCodeText disabled to produce an image without human‑readable text.
// Tags: code128, barcode, generation, notext, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code128 barcode image without displaying the human‑readable code text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, disables the code text, saves as PNG, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_no_text.png");

        // Initialize generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Hide the human‑readable code text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
// Title: Generate Australia Post FCC 62 barcode with unfilled bars
// Description: Demonstrates creating an Australia Post barcode (FCC 62) using Aspose.BarCode, disabling filled bars, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension, BarHeight, and FilledBars for Australia Post symbology. Developers commonly use these APIs to produce custom barcodes for mailing and logistics, adjusting visual properties and exporting to common image formats like PNG.
// Prompt: Produce an Australia Post barcode with FCC 62, set FilledBars false, and write PNG output.
// Tags: australia post, barcode, generation, png, filledbars, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates an Australia Post FCC 62 barcode with unfilled bars and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPostFCC62.png");

        // FCC 62 code: 8‑digit sorting code followed by 4‑character customer info
        string codeText = "6201234567ABCD";

        // Initialize the barcode generator for Australia Post symbology with the specified code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Optional visual settings: set module size and bar height
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Required setting: disable filled bars for the Australia Post barcode
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
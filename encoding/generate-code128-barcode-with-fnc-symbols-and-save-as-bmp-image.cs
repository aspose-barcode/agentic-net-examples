// Title: Generate Code128 barcode with FNC symbols and save as BMP
// Description: Demonstrates creating a Code128 barcode that includes FNC1, FNC2, and FNC3 symbols, then saving the result as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128, configure barcode parameters, and output images. Developers commonly need to embed special function characters in Code128 barcodes for GS1 applications, and this snippet shows the typical steps for such use cases.
// Prompt: Generate a Code128 barcode with FNC symbols and save as BMP image.
// Tags: code128, fnc, bmp, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode containing FNC symbols and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, builds the barcode text with FNC symbols, generates the barcode, and saves it.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory where the barcode image will be stored
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define FNC symbols using their Code128 character values (200‑202 correspond to FNC1‑FNC3)
        char fnc1 = (char)200; // FNC1
        char fnc2 = (char)201; // FNC2
        char fnc3 = (char)202; // FNC3

        // Build the barcode text by concatenating the data string with the FNC symbols
        string codeText = "Aspose" + fnc1 + fnc2 + fnc3;

        // Determine the full file path for the BMP output
        string outputPath = Path.Combine(outputDir, "Code128FNC.bmp");

        // Generate the barcode using the BarcodeGenerator class
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Optional: set the module (X) dimension to control barcode size (2 pixels per module)
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
// Title: Generate Code128 barcode with FNC symbols and save as TIFF
// Description: Demonstrates creating a Code128 barcode that includes FNC1, FNC2, and FNC3 symbols, then saving the result as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128 and embed special function characters. Developers often need to embed FNC symbols for GS1 data or custom application identifiers, and saving to various image formats like TIFF is a common requirement. The snippet shows setting barcode dimensions and exporting the image using BarCodeImageFormat.
// Prompt: Generate a Code128 barcode with FNC symbols and save as TIFF image.
// Tags: code128, fnc symbols, barcode generation, tiff output, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode containing FNC symbols and saving it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, builds the barcode text with FNC characters,
    /// generates the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting TIFF file
        string outputFile = Path.Combine(outputDir, "Code128FNC.tiff");

        // Unicode representations of FNC1, FNC2, and FNC3 for Code128
        string fnc1 = "\u00F1";
        string fnc2 = "\u00F2";
        string fnc3 = "\u00F3";

        // Assemble the barcode text: normal characters plus FNC symbols
        string codeText = "ABC" + fnc1 + "123" + fnc2 + fnc3;

        // Create a BarcodeGenerator for Code128 with the prepared text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a TIFF image
            generator.Save(outputFile, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}
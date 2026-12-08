// Title: Generate Code128 Barcode with FNC Symbols and Save as PNG
// Description: Demonstrates creating a Code128 barcode that includes FNC1, FNC2, and FNC3 symbols, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Code128 to embed special function characters (FNC symbols) in a barcode. Typical use cases include encoding application identifiers, GS1 data, or other control characters required by industry standards. Developers often need to customize dimensions and export the barcode to common image formats such as PNG.
// Prompt: Generate a Code128 barcode with FNC symbols and save as PNG image.
// Tags: code128, fnc, barcode, generation, png, aspose.barcode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode containing FNC symbols and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, builds barcode text with FNC symbols, generates the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "Code128FNC.png");

        // Construct Code128 text with FNC1, FNC2, and FNC3 symbols.
        // FNC symbols are represented by characters 200, 201, and 202 respectively.
        string codeText = "Aspose" + ((char)200).ToString() + ((char)201).ToString() + ((char)202).ToString();

        // Initialize the barcode generator with Code128 symbology and the prepared text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
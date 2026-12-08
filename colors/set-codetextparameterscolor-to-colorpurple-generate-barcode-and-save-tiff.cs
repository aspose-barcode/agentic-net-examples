// Title: Generate a Code128 barcode with purple code text and save as TIFF
// Description: Demonstrates how to set the CodeText color to purple using Aspose.BarCode, generate a Code128 barcode, and save the image as a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to customize barcode appearance. Typical use cases include creating branded barcodes with specific text colors for printing or digital distribution. Developers often need to adjust visual properties like text color, font, and image format when integrating barcode generation into applications.
// Prompt: Set CodeTextParameters.Color to Color.Purple, generate barcode, and save TIFF.
// Tags: code128, barcode, colortext, tiff, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with purple code text and saves it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.tiff");

        // Create a BarcodeGenerator for Code128 with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            // Set the color of the barcode's code text to purple.
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.Purple;

            // Save the generated barcode as a TIFF image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
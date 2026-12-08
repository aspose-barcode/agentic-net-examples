// Title: Generate secondary Code128 barcode with custom X-dimension and save as PNG
// Description: Demonstrates how to set the X-dimension of a Code128 barcode to 1 pixel for a secondary barcode and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcodes programmatically. Typical scenarios include generating labels, tickets, or inventory tags where precise barcode dimensions are required. Developers often need to adjust barcode parameters such as X-dimension to meet printing specifications.
// Prompt: Adjust Parameters.Barcode.XDimension.Pixels to 1 for secondary barcode generation and save PNG image.
// Tags: code128, x-dimension, png, barcode generation, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a secondary Code128 barcode with a custom X‑dimension and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and writes the PNG file to the current directory.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "secondary_barcode.png");

        // Initialize the barcode generator for Code128 symbology with the text "Secondary".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Secondary"))
        {
            // Set the X-dimension (module width) to 1 pixel for the secondary barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 1f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
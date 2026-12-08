// Title: Apply custom padding to a Code128 barcode and save as PNG
// Description: Demonstrates how to set individual padding values (left, top, right, bottom) for a barcode using Aspose.BarCode and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class and its Parameters.Barcode.Padding properties. Developers often need to adjust barcode margins for layout or printing requirements, and this snippet shows the typical pattern for configuring padding and exporting the barcode to a common image format.
// Prompt: Apply Padding.Left 15 pixels, Padding.Top 20 pixels, Padding.Right 15 pixels, Padding.Bottom 20 pixels, then save PNG.
// Tags: barcode, code128, padding, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode with custom padding and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures padding, generates the barcode, and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_padding.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set individual padding values in pixels.
            generator.Parameters.Barcode.Padding.Left.Pixels = 15f;
            generator.Parameters.Barcode.Padding.Top.Pixels = 20f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 15f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 20f;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
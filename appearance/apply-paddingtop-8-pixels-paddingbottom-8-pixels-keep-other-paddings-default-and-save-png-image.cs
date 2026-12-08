// Title: Apply Top and Bottom Padding to a Code128 Barcode and Save as PNG
// Description: Demonstrates how to set the top and bottom padding of a Code128 barcode to 8 pixels using Aspose.BarCode and save the result as a PNG image.
// Category-Description: This example belongs to the barcode generation and image formatting category of Aspose.BarCode. It shows how to configure barcode appearance properties such as padding using the BarcodeGenerator and its Parameters.Barcode.Padding API. Developers often need to adjust padding to control whitespace around the barcode for printing or UI layout.
// Prompt: Apply Padding.Top 8 pixels, Padding.Bottom 8 pixels, keep other paddings default, and save PNG image.
// Tags: code128, padding, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode with custom top and bottom padding and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_padding.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the top padding to 8 pixels.
            generator.Parameters.Barcode.Padding.Top.Pixels = 8f;

            // Set the bottom padding to 8 pixels.
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 8f;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
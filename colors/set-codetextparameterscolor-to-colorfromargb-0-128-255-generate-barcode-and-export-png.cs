// Title: Generate Code128 barcode with custom text color and save as PNG
// Description: Demonstrates how to set the CodeText color of a Code128 barcode to a specific ARGB value, generate the barcode, and export it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to customize barcode appearance. Developers often need to modify text color, size, or font when creating barcodes for branding or readability, and then save them in common image formats such as PNG.
// Prompt: Set CodeTextParameters.Color to Color.FromArgb(0,128,255), generate barcode, and export PNG.
// Tags: code128, barcode, color, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode, applies a custom text color,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the color of the human‑readable text to a specific ARGB value (0,128,255).
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.FromArgb(0, 128, 255);

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
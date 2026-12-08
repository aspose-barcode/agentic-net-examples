// Title: Set PDF417 barcode background and bar colors
// Description: Demonstrates how to change the background to light gray and the bar (foreground) color to dark gray for a PDF417 barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating color customization of barcodes. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create and save a barcode image. Developers often need to adjust visual appearance for branding or readability, making color settings a common requirement.
// Prompt: Set the background color to light gray and bar color to dark gray for a PDF417 barcode.
// Tags: pdf417, barcode, color, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a PDF417 barcode with custom background and bar colors and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies color settings, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "pdf417.png");

        // Create a BarcodeGenerator for PDF417 symbology with the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "1234567890"))
        {
            // Set the background color to light gray
            generator.Parameters.BackColor = Color.LightGray;
            // Set the bar (foreground) color to dark gray
            generator.Parameters.Barcode.BarColor = Color.DarkGray;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
    }
}
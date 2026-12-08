// Title: Generate Code128 Barcode with Custom Text and Background Colors and Save as PNG
// Description: Demonstrates how to set the barcode text color and background color using Aspose.BarCode, generate a Code128 barcode, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, BaseGenerationParameters, and CodeTextParameters to customize visual appearance of barcodes. Typical use cases include branding, UI integration, and printing where specific colors are required. Developers often need to adjust text and background colors before exporting to common image formats.
// Prompt: Configure CodeTextParameters.Color LightSlateGray and BaseGenerationParameters.BackColor MistyRose, generate barcode, output PNG.
// Tags: code128, barcode, color, background, png, aspose.barcode, generation, codetextparameters, basegenerationparameters

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with custom text and background colors
/// and saves it as a PNG file using the Aspose.BarCode library.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "barcode.png";

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the background color of the barcode image
            generator.Parameters.BackColor = Aspose.Drawing.Color.MistyRose;

            // Set the color of the human‑readable text displayed with the barcode
            generator.Parameters.Barcode.CodeTextParameters.Color = Aspose.Drawing.Color.LightSlateGray;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
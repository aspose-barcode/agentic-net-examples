// Title: Generate Code128 barcode with custom colors and save as PNG
// Description: Demonstrates how to create a Code128 barcode, set the bar color to DarkRed and the background to LightYellow, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce customized barcode images. Typical scenarios include creating labeled assets, inventory tags, or receipts where visual styling such as foreground and background colors is required. Developers often need to adjust colors, sizes, and formats to match branding or printing requirements.
// Prompt: Create barcode with BarcodeParameters.BarColor DarkRed and BaseGenerationParameters.BackColor LightYellow, save PNG.
// Tags: code128, barcode, color, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with custom foreground and background colors and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, applies colors, saves the file, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the barcode bars (foreground) color to DarkRed
            generator.Parameters.Barcode.BarColor = Color.DarkRed;

            // Set the image background color to LightYellow
            generator.Parameters.BackColor = Color.LightYellow;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
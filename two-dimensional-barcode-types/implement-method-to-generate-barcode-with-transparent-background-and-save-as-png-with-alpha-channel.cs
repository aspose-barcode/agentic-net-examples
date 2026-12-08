// Title: Generate a Code128 barcode with transparent background saved as PNG
// Description: Demonstrates creating a Code128 barcode, setting a transparent background, and saving it as a PNG that retains the alpha channel.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to configure barcode appearance using BarcodeGenerator, set background colors, and export to formats supporting transparency such as PNG. Developers working with barcode rendering often need to customize visual properties and produce images for UI overlays or web graphics.
// Prompt: Implement method to generate barcode with transparent background and save as PNG with alpha channel.
// Tags: code128, barcode, transparent background, png, alpha channel, aspose.barcode, image generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a barcode with a transparent background and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Prepares output folder, generates the barcode, and reports the saved file path.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the barcode content and the full path for the resulting image
        string barcodeText = "1234567890";
        string outputPath = Path.Combine(outputDir, "transparent_barcode.png");

        // Generate the barcode with a transparent background and save it as PNG
        GenerateTransparentBarcode(barcodeText, outputPath);

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Generates a Code128 barcode with a transparent background and saves it as a PNG file.
    /// </summary>
    /// <param name="codeText">The text to encode in the barcode.</param>
    /// <param name="filePath">The full file path where the PNG image will be saved.</param>
    static void GenerateTransparentBarcode(string codeText, string filePath)
    {
        // Initialize the barcode generator with Code128 symbology and the provided text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the background color to transparent
            generator.Parameters.BackColor = Color.Transparent;

            // Save the barcode as a PNG image, which supports an alpha channel
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
    }
}
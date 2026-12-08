// Title: Generate a Code128 barcode with custom colors
// Description: Demonstrates how to create a Code128 barcode image with a blue foreground and light‑gray background to enhance contrast when printed.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcode images. Typical scenarios include customizing barcode appearance (colors, size, format) for printing or display. Developers often need to adjust visual properties to meet branding or readability requirements, and this snippet illustrates those common operations.
// Prompt: Apply blue foreground color and light‑gray background color to improve printed barcode contrast.
// Tags: barcode, code128, color, foreground, background, image, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with custom foreground and background colors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a barcode image with blue bars on a light‑gray background and saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "colored_barcode.png");

        // Text to encode in the barcode
        string codeText = "1234567890";

        // Initialize the barcode generator with Code128 symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the barcode (foreground) color to blue
            generator.Parameters.Barcode.BarColor = Color.Blue;

            // Set the image background color to light gray
            generator.Parameters.BackColor = Color.LightGray;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
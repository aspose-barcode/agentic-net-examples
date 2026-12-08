// Title: Generate a Code128 barcode with custom colors and save as PNG
// Description: Demonstrates how to set specific bar and background colors for a barcode using Aspose.BarCode and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Developers often need to customize barcode appearance—such as bar color, background, and border—to match branding or UI requirements, and then export the image in common formats like PNG.
// Prompt: Configure barcode generation to use a specific color palette for bars and background, exporting as PNG.
// Tags: code128, color-customization, png, barcodegenerator, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with custom bar, background, and border colors,
/// then saves the barcode as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG image
        string outputPath = Path.Combine(outputDir, "custom_color_barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the color of the bars (foreground)
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;

            // Set the background color of the barcode image
            generator.Parameters.BackColor = Aspose.Drawing.Color.LightYellow;

            // Optionally configure a border around the barcode
            generator.Parameters.Border.Color = Aspose.Drawing.Color.DarkGray;
            generator.Parameters.Border.Width.Pixels = 2f;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
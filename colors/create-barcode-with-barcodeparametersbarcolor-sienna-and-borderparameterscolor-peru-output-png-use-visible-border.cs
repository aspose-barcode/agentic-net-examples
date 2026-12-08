// Title: Create Code128 barcode with custom bar and border colors
// Description: Generates a Code128 barcode, applies a Sienna bar color, adds a visible Peru-colored border, and saves the image as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation, focusing on visual customization using BarcodeGenerator, EncodeTypes, and BarCodeImageFormat. Developers often need to adjust barcode appearance—such as bar colors, borders, and image formats—for branding or UI integration. The snippet shows typical usage of the Parameters property to modify BarColor, Border visibility, color, and width before saving the result.
// Prompt: Create barcode with BarcodeParameters.BarColor Sienna and BorderParameters.Color Peru, output PNG. Use a visible border.
// Tags: code128, barcode, generation, color, border, png, aspose.barcode, aspnet

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Code128 barcode with custom bar and border colors,
/// then save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies visual settings, and writes the file.
    /// </summary>
    static void Main()
    {
        // Define the output file path.
        string outputPath = "barcode.png";

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567"))
        {
            // Set the bar (foreground) color to Sienna.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Sienna;

            // Enable the border and configure its appearance.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Color = Aspose.Drawing.Color.Peru;
            generator.Parameters.Border.Width.Pixels = 2f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
// Title: Generate Code128 barcode with custom colors and PNG output
// Description: This example creates a Code128 barcode, applies a silver background and a gold visible border, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on BaseGenerationParameters and BorderParameters. Shows how to customize visual appearance (background, border) of barcodes, a common requirement for branding or printing. Useful for developers needing to produce styled barcodes with Aspose.BarCode API.
// Prompt: Apply BaseGenerationParameters.BackColor Silver and BorderParameters.Color Gold, generate barcode, and output PNG. Use a visible border.
// Tags: code128, barcode generation, png, backcolor, border, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with a silver background,
/// a visible gold border, and saving it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, applies visual customizations,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the background color of the barcode to silver.
            generator.Parameters.BackColor = Color.Silver;

            // Make the border visible.
            generator.Parameters.Border.Visible = true;

            // Set the border color to gold.
            generator.Parameters.Border.Color = Color.Gold;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
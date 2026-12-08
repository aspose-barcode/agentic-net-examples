// Title: Apply MistyRose background color to a Code128 barcode
// Description: This example generates a Code128 barcode, sets a soft MistyRose background, and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode image customization, focusing on background color settings. It uses BarcodeGenerator, EncodeTypes, and Parameters classes to modify visual appearance. Developers often need to adjust barcode aesthetics for branding or UI integration, and this snippet shows the typical approach for setting colors before rendering.
// Prompt: Apply a custom background color named “MistyRose” to create a soft pastel appearance for the barcode.
// Tags: code128, background-color, png, aspose.barcode, barcodegenerator, parameters, color

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates applying a custom background color to a barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode with a MistyRose background and saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Define the file path where the barcode image will be saved
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MistyRoseBarcode.png");

        // Define the text to encode in the barcode
        string codeText = "Sample123";

        // Initialize the barcode generator with Code128 symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set a soft pastel background color
            generator.Parameters.BackColor = Color.MistyRose;

            // Optional: keep default bar color (black) or set a complementary color
            // generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the generated barcode image to the specified path in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
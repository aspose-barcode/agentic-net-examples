// Title: Generate Code128 barcode with colored border and text, export as PNG
// Description: Demonstrates how to create a Code128 barcode, apply a visible DarkOliveGreen border and LightSalmon code text, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, BorderParameters, and CodeTextParameters to customize barcode appearance. Typical use cases include branding, UI display, and printable labels where visual styling such as border color and text color are required. Developers often need to adjust these parameters to match corporate design guidelines.
// Prompt: Generate barcode using BorderParameters.Color DarkOliveGreen and CodeTextParameters.Color LightSalmon, export PNG. Use a visible border.
// Tags: code128, border, colortext, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with a colored border and code text, then saves it as a PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, applies styling, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample"))
        {
            // Enable the border and set its visual properties
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Color = Color.DarkOliveGreen;
            generator.Parameters.Border.Width.Pixels = 2f;
            generator.Parameters.Border.DashStyle = BorderDashStyle.Solid;

            // Set the code text color and position it below the barcode
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.LightSalmon;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
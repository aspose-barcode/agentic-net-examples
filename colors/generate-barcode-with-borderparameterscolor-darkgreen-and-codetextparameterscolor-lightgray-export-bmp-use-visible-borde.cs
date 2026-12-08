// Title: Generate Code128 barcode with colored border and text, export as BMP
// Description: Demonstrates how to create a Code128 barcode, apply a dark‑green border and light‑gray text, and save the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, BorderParameters, and CodeTextParameters to customize visual appearance. Typical scenarios include branding, UI display, or printing where specific colors and borders are required. Developers often need to adjust border visibility, color, width, dash style, and text color before exporting to various image formats.
// Prompt: Generate barcode with BorderParameters.Color DarkGreen and CodeTextParameters.Color LightGray, export BMP. Use a visible border.
// Tags: code128, border, color, bmp, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with a visible dark‑green border and light‑gray text, saved as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, applies styling, and saves the file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.bmp");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable the border and set its visual properties
            generator.Parameters.Border.Visible = true;               // Show the border
            generator.Parameters.Border.Color = Color.DarkGreen;      // Border color
            generator.Parameters.Border.Width.Pixels = 2f;            // Border thickness
            generator.Parameters.Border.DashStyle = BorderDashStyle.Solid; // Solid line style

            // Set the color of the human‑readable barcode text
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.LightGray;

            // Save the generated barcode image as a BMP file
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
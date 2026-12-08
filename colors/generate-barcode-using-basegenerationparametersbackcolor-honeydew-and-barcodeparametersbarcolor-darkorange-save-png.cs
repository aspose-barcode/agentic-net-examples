// Title: Generate Code128 barcode with custom colors and save as PNG
// Description: Demonstrates how to create a Code128 barcode, set the background to Honeydew and the bar color to DarkOrange, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, BaseGenerationParameters, and BarcodeParameters to customize barcode appearance. Typical use cases include branding, UI integration, and printing where specific colors are required. Developers often need to adjust colors, symbology, and output formats when generating barcodes programmatically.
// Prompt: Generate barcode using BaseGenerationParameters.BackColor Honeydew and BarcodeParameters.BarColor DarkOrange, save PNG.
// Tags: code128, barcode generation, color customization, png output, aspose.barcode, basegenerationparameters, barcodeparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom background and bar colors,
/// then saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures colors,
    /// saves the barcode image, and reports the result.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        try
        {
            // Initialize the barcode generator with Code128 symbology and sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
            {
                // Set the background color of the barcode image to Honeydew
                generator.Parameters.BackColor = Color.Honeydew;

                // Set the color of the barcode bars to DarkOrange
                generator.Parameters.Barcode.BarColor = Color.DarkOrange;

                // Save the generated barcode as a PNG file at the specified location
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}
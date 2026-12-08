// Title: Generate Code128 Barcode as SVG with Custom SVG Settings
// Description: Creates a Code128 barcode and saves it as an SVG file, configuring the SVG output to embed the human‑readable text inside a <text> element and using HSLA color mode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, demonstrating how to customize SVG output parameters such as IsTextDrawnInTextElement and SvgColorMode. It uses the BarcodeGenerator class together with EncodeTypes, BarCodeImageFormat, and the Parameters.Image.Svg property. Developers often need to generate vector barcodes for web or print, adjust color models, and control text rendering within the SVG.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsTextDrawnInTextElement=true, SvgColorMode=HSLA.
// Tags: code128, svg, barcode, generation, aspose.barcode, image, svgsettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode saved as an SVG file with specific SVG rendering options.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies SVG settings, and saves the result.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.svg");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Configure SVG-specific parameters:
            // - Embed human‑readable text inside a <text> element.
            // - Use HSLA color mode for the SVG output.
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = true;
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.HSLA;

            try
            {
                // Save the generated barcode as an SVG file.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"SVG barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during the save operation.
                Console.WriteLine($"Error saving SVG barcode: {ex.Message}");
            }
        }
    }
}
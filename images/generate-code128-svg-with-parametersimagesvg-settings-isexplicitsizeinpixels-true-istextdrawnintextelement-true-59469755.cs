// Title: Generate Code128 Barcode as SVG with Custom SVG Settings
// Description: Creates a Code128 barcode and saves it as an SVG file, configuring explicit pixel size, text rendering, and RGB color mode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, demonstrating how to customize SVG output using the Parameters.Image.Svg properties. It showcases the BarcodeGenerator class with EncodeTypes.Code128, and typical use cases include generating scalable vector barcodes for web or print where precise sizing and color control are required. Developers often need to adjust SVG settings such as explicit pixel dimensions, text element rendering, and color mode to integrate barcodes seamlessly into SVG graphics.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=true, IsTextDrawnInTextElement=true, SvgColorMode=RGB.
// Tags: code128, svg, barcode, aspose.barcode, image generation, svg settings, rgb, explicit size, text element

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
    /// Entry point of the example. Generates the barcode and writes it to the file system.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.svg");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Configure SVG image parameters:
            // - Use explicit pixel size for the SVG canvas.
            // - Render the barcode text inside a <text> element.
            // - Set the color mode to RGB.
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = true;
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = true;
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.RGB;

            try
            {
                // Save the generated barcode as an SVG file.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during the save operation.
                Console.WriteLine($"Failed to save SVG: {ex.Message}");
            }
        }
    }
}
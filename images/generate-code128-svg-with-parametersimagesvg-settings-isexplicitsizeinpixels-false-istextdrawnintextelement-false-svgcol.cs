// Title: Generate Code128 Barcode as SVG with Custom SVG Settings
// Description: Creates a Code128 barcode and saves it as an SVG file using Aspose.BarCode with specific SVG rendering options.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Image.Svg parameters such as explicit size, text rendering, and color mode. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and SvgColorMode settings—common tasks for developers needing scalable vector barcode outputs for web or print.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=false, IsTextDrawnInTextElement=false, SvgColorMode=HSL.
// Tags: code128, svg, barcode, generation, aspose.barcode, image.svg, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode saved as an SVG file with custom SVG rendering parameters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, applies SVG settings, and writes the file to a temporary location.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine a temporary file path for the generated SVG.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.svg");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
            {
                // Configure SVG-specific rendering options.
                generator.Parameters.Image.Svg.IsExplicitSizeInPixels = false;          // Use relative units instead of absolute pixels.
                generator.Parameters.Image.Svg.IsTextDrawnInTextElement = false;      // Render barcode text as separate elements.
                generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.HSL;       // Use HSL color mode for SVG output.

                // Save the barcode as an SVG file.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Code128 SVG saved to: {outputPath}");
            }
        }
        catch (BarCodeException ex)
        {
            // Handle errors specific to barcode generation.
            Console.WriteLine("Failed to generate Code128 SVG: " + ex.Message);
        }
        catch (Exception ex)
        {
            // Handle any other unexpected errors.
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
    }
}
// Title: Generate Code128 Barcode as SVG with Custom SVG Settings
// Description: Creates a Code128 barcode and saves it as an SVG file while configuring specific SVG rendering options.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class together with the Parameters.Image.Svg settings. Developers often need to customize SVG output—such as disabling explicit pixel sizing, controlling text rendering, or selecting a color mode—to integrate barcodes into web pages or vector graphics workflows. The snippet shows typical steps: instantiate a generator, adjust SVG properties, and export the image.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=false, IsTextDrawnInTextElement=false, SvgColorMode=HSL.
// Tags: code128, svg, barcode, generation, aspose.barcode, image, svgsettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode saved as an SVG with custom SVG parameters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, applies SVG settings, and saves the file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output SVG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.svg");

        // Initialize the barcode generator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Configure SVG image settings:
            // - Do not use explicit pixel dimensions
            // - Render barcode text as plain characters, not within a <text> element
            // - Use HSL color mode for SVG output
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = false;
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = false;
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.HSL;

            // Attempt to save the generated barcode as an SVG file
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle potential licensing restrictions in evaluation mode
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("SVG export requires a full license for symbologies other than Code39.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}
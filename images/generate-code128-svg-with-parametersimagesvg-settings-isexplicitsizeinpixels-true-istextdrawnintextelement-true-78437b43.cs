// Title: Generate Code128 barcode as SVG with custom image parameters
// Description: Demonstrates how to create a Code128 barcode and save it as an SVG file while configuring explicit pixel size, text rendering, and RGBA color mode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and Parameters.Image.Svg settings. Developers often need to customize SVG output for web or print, adjusting size units, text placement, and color models. The snippet illustrates typical steps: initializing the generator, setting SVG-specific options, and handling licensing constraints.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=true, IsTextDrawnInTextElement=true, SvgColorMode=RGBA.
// Tags: code128, svg, barcode generation, aspose.barcode, parameters.image.svg, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode and saves it as an SVG file
/// with specific SVG rendering parameters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies SVG settings,
    /// and writes the output to a temporary directory.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory and file path
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Code128.svg");

        // Initialize the barcode generator for Code128 with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Configure SVG image parameters
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = true;          // Use pixel units for size
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = true;      // Render text inside a <text> element
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.RGBA;      // Output colors in RGBA format

            // Attempt to save the barcode as an SVG file, handling evaluation license limitations
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"SVG barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the evaluation license restricts this operation
                if (ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Evaluation license does not support Code128 SVG output.");
                }
                else
                {
                    Console.WriteLine($"Error generating SVG: {ex.Message}");
                }
            }
        }
    }
}
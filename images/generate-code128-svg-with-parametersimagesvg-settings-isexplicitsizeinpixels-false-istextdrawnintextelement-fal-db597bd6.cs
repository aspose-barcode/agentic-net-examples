// Title: Generate Code128 barcode as SVG with custom image parameters
// Description: Demonstrates creating a Code128 barcode and saving it as an SVG file while configuring specific SVG rendering options.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to use the BarcodeGenerator class with the Parameters.Image.Svg settings. Typical use cases include exporting barcodes to scalable vector graphics for web or print, adjusting size handling, text rendering, and color mode. Developers often need to customize SVG output to match design requirements or integrate barcodes into responsive layouts.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=false, IsTextDrawnInTextElement=false, SvgColorMode=RGBA.
// Tags: code128, svg, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode and saves it as an SVG file
/// with specific SVG image parameters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures SVG settings,
    /// and writes the output to a temporary directory.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output directory and file path
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "Code128Svg");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "code128.svg");

        // --------------------------------------------------------------------
        // Define the barcode content (Code128 supports alphanumeric data)
        // --------------------------------------------------------------------
        string codeText = "1234567890";

        // --------------------------------------------------------------------
        // Initialize the barcode generator with the desired symbology and text
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // ----------------------------------------------------------------
            // Configure SVG-specific rendering options
            // ----------------------------------------------------------------
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = false;          // Use relative sizing instead of fixed pixel dimensions
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = false;      // Render barcode text as separate elements, not within a <text> tag
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.RGBA;       // Output colors with alpha channel support

            // ----------------------------------------------------------------
            // Attempt to save the barcode as an SVG file
            // ----------------------------------------------------------------
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"SVG barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // In evaluation mode, only certain symbologies are supported; handle that case gracefully
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("A valid license is required to export Code128 as SVG in evaluation mode.");
                }
                else
                {
                    Console.WriteLine($"Error saving SVG: {ex.Message}");
                }
            }
        }
    }
}
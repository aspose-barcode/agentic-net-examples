// Title: Generate Code128 Barcode as SVG with Custom SVG Settings
// Description: Creates a Code128 barcode saved as an SVG file, configuring SVG image parameters such as pixel sizing, text element rendering, and color mode.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It belongs to the barcode creation and image export category, where developers commonly set encoding types, customize image output options (e.g., SVG, PNG, JPEG), and handle licensing requirements. Typical use cases include generating scannable barcodes for web, print, or mobile applications.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=false, IsTextDrawnInTextElement=true, SvgColorMode=HSLA.
// Tags: code128, svg, barcode, generation, aspose.barcode, image, svgsettings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code128 barcode and save it as an SVG file
/// with specific SVG rendering options using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies SVG settings,
    /// and saves the result to a temporary file.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the SVG output
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.svg");

        // Initialize the barcode generator with Code128 symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Configure SVG image settings
            // Do not use explicit pixel dimensions for the SVG canvas
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = false;
            // Render the barcode text inside a <text> element rather than as a path
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = true;
            // Use HSLA color mode for SVG elements
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.HSLA;

            try
            {
                // Save the generated barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the exception is related to licensing
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("A valid license is required for SVG export of Code128 barcode.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}
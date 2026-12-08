// Title: Generate Code128 barcode as SVG with custom SVG settings
// Description: Demonstrates creating a Code128 barcode and saving it as an SVG file while configuring SVG-specific parameters such as disabling text in a separate element and using RGB color mode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128 and adjust Parameters.Image.Svg properties. Typical use cases include producing scalable vector graphics for web or print, customizing SVG output, and handling licensing requirements. Developers often need to control SVG rendering options like text placement and color mode when integrating barcodes into vector-based designs.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsTextDrawnInTextElement=false, SvgColorMode=RGB.
// Tags: code128, svg, barcode-generation, parameters, image, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an SVG file
/// with specific SVG rendering options.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a temporary output directory, configures the barcode generator,
    /// and saves the resulting SVG file while handling potential licensing errors.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the SVG output file
        string outputPath = Path.Combine(outputDir, "code128.svg");

        // Initialize the barcode generator for Code128 with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Configure SVG-specific parameters:
            // - Do not draw the human‑readable text in a separate <text> element
            // - Use RGB color mode for the SVG output
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = false;
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.RGB;

            try
            {
                // Save the barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the exception is related to licensing
                if (ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("A valid license is required for SVG export of Code128 barcode.");
                }
                else
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
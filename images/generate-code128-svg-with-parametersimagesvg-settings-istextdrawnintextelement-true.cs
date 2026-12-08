// Title: Generate Code128 barcode as SVG with text drawn in a separate text element
// Description: Demonstrates creating a Code128 barcode and saving it as an SVG file while configuring the SVG output to place the human‑readable text inside a <text> element.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to use BarcodeGenerator with EncodeTypes.Code128 and customize SVG rendering via Parameters.Image.Svg. Typical use cases include generating scalable vector barcodes for web or print, where developers need fine‑grained control over SVG text placement. The key API classes are BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and the nested Parameters.Image.Svg settings.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsTextDrawnInTextElement=true.
// Tags: code128, svg, barcode generation, aspose.barcode, image parameters, svg settings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode saved as an SVG file with custom SVG text rendering settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a barcode, configures SVG options, saves the file, and reports success or errors.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "Code128Example.svg");

        // The data to encode in the barcode
        string codeText = "123456";

        // Initialize the barcode generator with Code128 symbology and the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Configure SVG rendering to draw the human‑readable text inside a <text> element
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = true;

            try
            {
                // Save the generated barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the exception is related to evaluation licensing
                if (ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("A valid license is required to export Code128 as SVG in evaluation mode.");
                }
                else
                {
                    Console.WriteLine($"Error generating barcode: {ex.Message}");
                }
            }
        }
    }
}
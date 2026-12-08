// Title: Generate Code128 barcode as SVG with explicit pixel size and text element options
// Description: Demonstrates creating a Code128 barcode and saving it as an SVG file while configuring SVG image parameters such as explicit pixel size, text rendering in a text element, and RGB color mode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on image output customization. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters.Image.Svg settings to control SVG rendering details. Developers commonly need to generate barcodes for web or print with precise sizing and color specifications, and this snippet illustrates the typical API calls for those scenarios.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=true, IsTextDrawnInTextElement=true, SvgColorMode=RGB.
// Tags: code128, svg, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an SVG file
/// with specific SVG rendering parameters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeExample");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting SVG file
        string outputPath = Path.Combine(outputDir, "code128.svg");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Configure SVG image parameters
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = true;          // Use explicit pixel dimensions
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = true;      // Render text inside a <text> element
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.RGB;      // Set color mode to RGB

            try
            {
                // Save the generated barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during the save operation
                Console.WriteLine("Unable to save SVG. " + ex.Message);
            }
        }
    }
}
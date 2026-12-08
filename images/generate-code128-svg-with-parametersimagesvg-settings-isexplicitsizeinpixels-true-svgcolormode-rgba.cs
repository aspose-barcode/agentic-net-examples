// Title: Generate Code128 barcode as SVG with explicit pixel size and RGBA color mode
// Description: Demonstrates creating a Code128 barcode and saving it as an SVG file using Aspose.BarCode, with image settings for explicit pixel dimensions and RGBA color mode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing how to configure SVG output parameters such as IsExplicitSizeInPixels and SvgColorMode. It uses the BarcodeGenerator class and related Parameter objects, typical for developers needing vector barcode graphics for web or print. The snippet illustrates setting image options, handling file paths, and saving the barcode in SVG format.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=true, SvgColorMode=RGBA.
// Tags: code128, svg, barcode, aspose.barcode, image generation, svgcolormode, explicit size, rgba

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as an SVG file with specific SVG image settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode, configures SVG parameters, and saves the result to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.svg");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Configure SVG image options: use explicit size in pixels and set color mode to RGBA
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = true;
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.RGBA;

            try
            {
                // Save the generated barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"SVG barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during the save operation
                Console.WriteLine($"Error saving SVG barcode: {ex.Message}");
            }
        }
    }
}
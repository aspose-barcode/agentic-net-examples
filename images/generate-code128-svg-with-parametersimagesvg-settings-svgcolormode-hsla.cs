// Title: Generate Code128 barcode as SVG with HSLA color mode
// Description: Demonstrates how to create a Code128 barcode and save it as an SVG file using Aspose.BarCode, configuring the SVG output to use HSLA color mode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and the Parameters.Image.Svg settings. Developers often need to customize SVG output, such as setting color modes, for web and graphic design workflows. The snippet shows typical steps: instantiate the generator, adjust SVG parameters, and save the barcode.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: SvgColorMode=HSLA.
// Tags: code128, svg, hsla, barcode, aspose.barcode, image generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode saved as an SVG file with HSLA color mode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures SVG color mode, and saves the result to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128_hsla.svg");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Configure the SVG output to use HSLA color mode.
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.HSLA;

            try
            {
                // Save the generated barcode as an SVG file.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"SVG barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle potential errors, such as license restrictions.
                Console.WriteLine("Failed to save SVG barcode. Evaluation license may only support Code39 for SVG format.");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
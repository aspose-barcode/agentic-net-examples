// Title: Generate Code128 barcode as SVG with RGBA color mode
// Description: Demonstrates creating a Code128 barcode and saving it as an SVG file using RGBA color mode.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to configure SVG output parameters such as color mode. It uses the BarcodeGenerator class with EncodeTypes and the Parameters.Image.Svg settings. Developers often need to produce vector barcode images for web or print, and this snippet shows the typical workflow for generating and saving an SVG barcode.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: SvgColorMode=RGBA.
// Tags: code128, svg, barcode, aspose.barcode, image generation, svgscolormode, rgba

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an SVG with RGBA color mode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output directory, configures the barcode generator, and saves the SVG file.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeExample");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated SVG file
        string outputPath = Path.Combine(outputDir, "code128.svg");

        // Initialize the barcode generator for Code128 with the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set SVG color mode to RGBA to include alpha channel information
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.RGBA;

            try
            {
                // Save the barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during saving
                Console.WriteLine($"Failed to save SVG: {ex.Message}");
            }
        }
    }
}
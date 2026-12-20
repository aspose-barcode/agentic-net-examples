// Title: Generate Code128 barcode as SVG with custom image parameters
// Description: Demonstrates creating a Code128 barcode and saving it as an SVG file while configuring explicit pixel size, text rendering, and HSL color mode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with Image.Svg settings. It highlights key API classes such as BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and SvgColorMode. Typical use cases include producing scalable vector graphics for web or print, where precise sizing and color control are required. Developers often need to adjust SVG output parameters to meet design specifications or integrate barcodes into existing SVG workflows.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=true, IsTextDrawnInTextElement=false, SvgColorMode=HSL.
// Tags: code128, barcode, svg, generation, parameters, image, aspose.barcode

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
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory inside the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        DirectoryInfo dirInfo = Directory.CreateDirectory(outputDir);

        // Build the full path for the SVG file
        string outputPath = Path.Combine(dirInfo.FullName, "code128.svg");

        // Initialize the barcode generator for Code128 with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Configure SVG image settings:
            // - Use explicit size in pixels
            // - Do not draw text inside a <text> element
            // - Use HSL color mode for SVG output
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = true;
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = false;
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.HSL;

            // Attempt to save the barcode as an SVG file
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Code128 SVG saved to: {outputPath}");
            }
            catch (BarCodeException ex)
            {
                // Handle errors that may occur in evaluation mode
                Console.WriteLine("Unable to save Code128 as SVG in evaluation mode:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
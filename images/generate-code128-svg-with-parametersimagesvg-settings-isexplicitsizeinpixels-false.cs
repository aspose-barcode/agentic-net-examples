// Title: Generate Code128 Barcode as SVG with Non-Pixel Size
// Description: This example creates a Code128 barcode and saves it as an SVG file, configuring the SVG image to use relative sizing rather than explicit pixel dimensions.
// Category-Description: Demonstrates Aspose.BarCode image generation for SVG output, focusing on the Parameters.Image.Svg settings. It shows how to use BarcodeGenerator with EncodeTypes.Code128, adjust the IsExplicitSizeInPixels property, and save the result using BarCodeImageFormat.Svg. Developers working with vector barcode rendering, web integration, or scalable graphics will find this pattern useful.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=false.
// Tags: code128, svg, barcode, aspose.barcode, image generation, svg parameters, isexplicitsizeinpixels

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode saved as an SVG file with non‑pixel sizing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures SVG parameters, and saves the file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.svg");

        // Initialize the barcode generator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Configure SVG output: use relative sizing instead of explicit pixel dimensions.
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = false;

            try
            {
                // Save the generated barcode as an SVG file.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Code128 SVG saved to: {outputPath}");
            }
            catch (BarCodeException ex)
            {
                // Handle any errors that occur during the save operation.
                Console.WriteLine("Failed to save Code128 as SVG: " + ex.Message);
            }
        }
    }
}
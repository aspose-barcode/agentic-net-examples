// Title: Generate Code128 Barcode as SVG with RGB Color Mode
// Description: Creates a Code128 barcode and saves it as an SVG file using RGB color mode.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate a barcode image, configure SVG-specific parameters, and export the result as an SVG file. It focuses on the BarcodeGenerator class, EncodeTypes enumeration, and the Parameters.Image.Svg settings, which are commonly used when developers need scalable vector graphics output for web or print. Typical use cases include generating high‑resolution barcodes for labels, invoices, or product packaging where SVG format and precise color control are required.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: SvgColorMode=RGB.
// Tags: code128, svg, barcode, generation, rgb, aspose.barcode, image, svgcolormode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as an SVG file with RGB color mode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and handles possible licensing errors.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output SVG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.svg");
        // Text to encode in the barcode.
        string codeText = "1234567890";

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Configure the SVG image to use RGB color mode.
            generator.Parameters.Image.Svg.SvgColorMode = SvgColorMode.RGB;

            try
            {
                // Save the generated barcode as an SVG file.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Detect licensing issues specific to SVG export in evaluation mode.
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("A valid license is required for SVG export of Code128 in evaluation mode.");
                }
                else
                {
                    Console.WriteLine($"Error generating barcode: {ex.Message}");
                }
            }
        }
    }
}
// Title: Generate Code128 barcode as SVG with explicit pixel size
// Description: Demonstrates creating a Code128 barcode and saving it as an SVG file with the image size defined explicitly in pixels.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure image parameters for SVG output. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common for developers needing custom-sized vector barcode images for web or print.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsExplicitSizeInPixels=true.
// Tags: code128, svg, barcode generation, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an SVG file
/// with explicit pixel dimensions using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.svg");
        // Text to encode in the barcode
        string codeText = "123456";

        // Initialize the barcode generator with Code128 symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Configure SVG image settings to use explicit size in pixels
            generator.Parameters.Image.Svg.IsExplicitSizeInPixels = true;

            try
            {
                // Save the generated barcode as an SVG file
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Code128 SVG saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if a licensing issue occurs
                if (ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("A valid license is required for SVG export of Code128.");
                }
                else
                {
                    // Output any other errors that may arise during generation
                    Console.WriteLine($"Error generating SVG: {ex.Message}");
                }
            }
        }
    }
}
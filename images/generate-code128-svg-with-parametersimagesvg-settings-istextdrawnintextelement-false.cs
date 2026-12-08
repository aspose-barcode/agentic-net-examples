// Title: Generate Code128 Barcode as SVG with Text Element Disabled
// Description: This example creates a Code128 barcode, saves it as an SVG file, and disables drawing the human‑readable text inside a <text> element.
// Category-Description: Demonstrates Aspose.BarCode image generation for SVG output, focusing on the Parameters.Image.Svg settings. It shows how to configure the BarcodeGenerator, adjust SVG rendering options such as IsTextDrawnInTextElement, and handle licensing exceptions. Useful for developers needing scalable vector barcode images in web or print workflows.
// Prompt: Generate a Code128 SVG with Parameters.Image.Svg settings: IsTextDrawnInTextElement=false.
// Tags: code128, svg, barcode, aspose.barcode, image generation, svg settings, istextdrawnintextelement

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode saved as an SVG file with the text element disabled.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures SVG options, saves the file, and reports status.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output SVG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.svg");

        // Initialize the barcode generator for Code128 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Disable drawing the human‑readable text inside a <text> element in the SVG output.
            generator.Parameters.Image.Svg.IsTextDrawnInTextElement = false;

            try
            {
                // Save the generated barcode as an SVG file.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the exception is related to licensing evaluation.
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("A valid license is required for SVG export of Code128.");
                }
                else
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
// Title: Generate Han Xin Barcode and Export to SVG
// Description: Demonstrates creating a Han Xin barcode with automatic encoding mode and saving it as an SVG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of the BarcodeGenerator class together with EncodeTypes.HanXin, HanXinEncodeMode, and BarCodeImageFormat.Svg to produce vector‑based barcode images. Typical scenarios include generating high‑resolution barcodes for print media, web display, or further graphic processing. Developers often need to configure encoding settings and handle licensing requirements when exporting to formats like SVG.
// Prompt: Generate a Han Xin barcode with EncodeMode set to Auto and export the generated image to SVG format.
// Tags: hanxin,barcode,generation,svg,aspose.barcode,encode-mode,auto

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Han Xin barcode with automatic encoding mode
/// and saves it as an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and handles possible licensing errors.
    /// </summary>
    static void Main()
    {
        // Text to encode in the barcode
        string codeText = "Sample123";

        // Build the full output path for the SVG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "hanxin.svg");

        // Initialize the barcode generator for Han Xin symbology with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Set the encoding mode to Auto so the library chooses the optimal mode
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;

            try
            {
                // Save the generated barcode as an SVG image
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Han Xin barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the exception is related to licensing
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("A valid license is required for SVG export of Han Xin barcode.");
                }
                else
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
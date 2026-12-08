// Title: Generate Code128 Barcode PDF with CMYK Caption Color
// Description: Demonstrates creating a Code128 barcode, adding a visible caption above, and saving it as a PDF with a custom CMYK caption color.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure image PDF parameters such as CMYKCaptionAboveColor, enable captions, and handle format fallback. Developers commonly use BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcodes in various formats, customizing appearance for print and digital media.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCaptionAboveColor=(5,5,5,0). Use nonempty visible captions.
// Tags: code128, barcode generation, pdf, cmykcolor, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with a custom CMYK caption color.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures caption and PDF color, and saves the result.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated files
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the primary PDF output
        string outputPath = Path.Combine(outputDir, "Code128.pdf");

        // Initialize the barcode generator for Code128 with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the caption above the barcode and set its text
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";

            // Apply a custom CMYK color to the caption (C,M,Y,K values range 0‑100)
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(5, 5, 5, 0);

            // Attempt to save the barcode as a PDF; handle possible evaluation‑license restrictions
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to save PDF (evaluation license may restrict formats for this symbology).");
                Console.WriteLine($"Error: {ex.Message}");

                // Fallback: save the barcode as a PNG image instead
                string fallbackPath = Path.Combine(outputDir, "Code128.png");
                generator.Save(fallbackPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode PNG saved to: {fallbackPath}");
            }
        }
    }
}
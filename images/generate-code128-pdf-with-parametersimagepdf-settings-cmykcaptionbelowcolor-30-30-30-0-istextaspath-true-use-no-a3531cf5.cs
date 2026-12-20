// Title: Generate Code128 Barcode PDF with Custom Caption Colors and Text as Path
// Description: Creates a Code128 barcode, adds visible captions, and saves it as a PDF using CMYK caption color and rendering text as vector paths.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance, caption visibility, and PDF image settings. It showcases key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which developers commonly use to produce printable barcodes with customized visual elements in PDF documents.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCaptionBelowColor=(30,30,30,0), IsTextAsPath=true. Use nonempty visible captions.
// Tags: code128, barcode, pdf, cmyk, caption, istextaspath, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom caption colors and text rendered as vector paths using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures captions and PDF image settings, and saves the result.
    /// </summary>
    static void Main()
    {
        // Determine output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define file paths for PDF and fallback PNG
        string pdfPath = Path.Combine(outputDir, "code128.pdf");
        string pngPath = Path.Combine(outputDir, "code128.png");

        // Initialize barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable and set non‑empty captions above and below the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Above Caption";
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Below Caption";

            // Configure PDF image settings: CMYK color for the below caption and render text as vector paths
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(30, 30, 30, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            // Attempt to save the barcode as a PDF; if it fails (e.g., evaluation mode), fall back to PNG
            try
            {
                generator.Save(pdfPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"PDF saved to: {pdfPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"PDF export failed: {ex.Message}");
                // Fallback: save as PNG image
                try
                {
                    generator.Save(pngPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"PNG fallback saved to: {pngPath}");
                }
                catch (Exception fallbackEx)
                {
                    Console.WriteLine($"Fallback PNG export also failed: {fallbackEx.Message}");
                }
            }
        }
    }
}
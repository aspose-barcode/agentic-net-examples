// Title: Generate Code128 Barcode PDF with CMYK Color Settings
// Description: Demonstrates creating a Code128 barcode PDF using Aspose.BarCode, applying custom CMYK colors for background, bars, and captions, and adding visible captions.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, illustrating how to configure image PDF parameters such as CMYK colors, caption visibility, and text. It uses the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed when developers need to produce printable barcode PDFs with precise color control for branding or printing requirements. The snippet serves as a reference for generating barcode PDFs with customized appearance.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCaptionAboveColor=(0,0,0,0), CMYKCaptionBelowColor=(0,0,0,0), CMYKBackColor=(0,0,0,100), CMYKBarColor=(0,0,0,0). Use nonempty visible captions. Set a black background for visible white captions.
// Tags: code128, pdf, cmyk, caption, barcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode PDF with custom CMYK color settings and visible captions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a barcode, configures PDF colors and captions, and saves the result.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize the barcode generator for Code128 symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable and set visible captions with white text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Above Caption";
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Below Caption";

            // Configure PDF-specific CMYK colors.
            // Caption colors are fully transparent (alpha = 0).
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(0, 0, 0, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(0, 0, 0, 0);
            // Background is opaque black (alpha = 100).
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 0, 0, 100);
            // Bar color is fully transparent (alpha = 0) to rely on background.
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 0, 0, 0);

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle potential licensing or export errors.
                Console.WriteLine("Failed to save PDF. Evaluation license may restrict PDF export for this symbology.");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
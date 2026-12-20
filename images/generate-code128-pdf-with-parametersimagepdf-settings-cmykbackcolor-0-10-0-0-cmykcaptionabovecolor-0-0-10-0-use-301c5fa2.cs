// Title: Generate Code128 PDF with CMYK colors and visible caption
// Description: This example creates a Code128 barcode, applies custom CMYK background and caption colors, and saves it as a PDF file.
// Category-Description: Demonstrates Aspose.BarCode PDF generation using BarcodeGenerator, focusing on image PDF parameters such as CMYKBackColor and CMYKCaptionAboveColor. Typical use cases include creating printable barcodes with brand‑specific colors and visible captions. Developers working with barcode rendering to PDF will find this pattern useful for customizing appearance.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,10,0,0), CMYKCaptionAboveColor=(0,0,10,0). Use nonempty visible captions.
// Tags: code128, pdf, cmyk, caption, aspose.barcode, barcodegenerator, image.pdf

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK colors and a visible caption.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, configures the barcode generator, and saves the PDF.
    /// </summary>
    static void Main()
    {
        // Define output folder and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PDF file
        string pdfPath = Path.Combine(outputDir, "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set PDF-specific CMYK colors for background and caption
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 10, 0, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(0, 0, 10, 0);

            // Configure the caption that appears above the barcode
            generator.Parameters.CaptionAbove.Visible = true;               // Make caption visible
            generator.Parameters.CaptionAbove.Text = "Sample Caption";      // Non‑empty caption text
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;        // Font size

            // Attempt to save the barcode as a PDF, handling any evaluation‑mode restrictions
            try
            {
                generator.Save(pdfPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"PDF saved to: {pdfPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving PDF: {ex.Message}");
            }
        }
    }
}
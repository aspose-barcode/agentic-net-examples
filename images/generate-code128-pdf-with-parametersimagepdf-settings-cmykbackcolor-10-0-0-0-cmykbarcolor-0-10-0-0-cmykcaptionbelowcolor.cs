// Title: Generate Code128 Barcode PDF with CMYK Colors and Captions
// Description: Demonstrates creating a Code128 barcode, applying CMYK color settings for background, bars, and caption, and saving it as a PDF file.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and PDF image parameters. Typical use cases include producing printable barcodes with custom color schemes and visible captions for packaging, labeling, or documentation. Developers often need to adjust CMYK colors and caption visibility when integrating barcodes into print-ready PDFs.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(10,0,0,0), CMYKBarColor=(0,10,0,0), CMYKCaptionBelowColor=(0,0,10,0). Use nonempty visible captions.
// Tags: code128, barcode, pdf, cmyk, caption, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode PDF with custom CMYK colors and visible captions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PDF.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Apply CMYK color settings for PDF rendering
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(10, 0, 0, 0);
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 10, 0, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(0, 0, 10, 0);

            // Enable and set visible captions above and below the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";

            // Attempt to save the barcode as a PDF; handle potential licensing exceptions
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save PDF: {ex.Message}");
            }
        }
    }
}
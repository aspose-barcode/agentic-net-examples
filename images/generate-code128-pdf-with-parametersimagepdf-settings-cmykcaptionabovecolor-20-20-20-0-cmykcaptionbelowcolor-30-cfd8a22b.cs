// Title: Generate Code128 Barcode PDF with Custom Caption Colors
// Description: Creates a PDF file containing a Code128 barcode with visible captions above and below, applying specific CMYK colors and rendering text as vector paths.
// Category-Description: This example demonstrates Aspose.BarCode's barcode generation capabilities for PDF output. It showcases the use of BarcodeGenerator, EncodeTypes, and PDF image parameters such as CMYK caption colors and text rendering options. Typical use cases include producing printable barcodes with styled captions for packaging, labeling, and documentation. Developers working with barcode creation in .NET often need to customize appearance and export formats, making this a reference for PDF-specific settings.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCaptionAboveColor=(20,20,20,0), CMYKCaptionBelowColor=(30,30,30,0), IsTextAsPath=false. Use nonempty visible captions.
// Tags: code128, barcode, pdf, caption, cmyk, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code128 barcode PDF with custom caption colors and text rendering options using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode PDF and saves it to a temporary location.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable and configure the caption displayed above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Above Caption";

            // Enable and configure the caption displayed below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Below Caption";

            // Apply PDF-specific image settings:
            // - Set CMYK color for the caption above the barcode.
            // - Set CMYK color for the caption below the barcode.
            // - Render text as vector paths instead of outlines.
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(20, 20, 20, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(30, 30, 30, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = false;

            // Attempt to save the generated barcode as a PDF file.
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save PDF: {ex.Message}");
            }
        }
    }
}
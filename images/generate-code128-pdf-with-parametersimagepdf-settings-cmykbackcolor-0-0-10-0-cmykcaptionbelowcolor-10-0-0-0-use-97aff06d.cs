// Title: Generate Code128 Barcode PDF with CMYK Colors and Captions
// Description: Demonstrates creating a Code128 barcode saved as a PDF file, applying custom CMYK background and caption colors, and adding visible captions above and below the barcode.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and PDF image parameters such as CMYKBackColor and CMYKCaptionBelowColor. Typical use cases include producing printable barcodes with brand‑specific colors and descriptive text. Developers often need to customize PDF appearance, set caption visibility, and handle evaluation license limitations.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,0,10,0), CMYKCaptionBelowColor=(10,0,0,0). Use nonempty visible captions.
// Tags: code128, pdf, cmyk, caption, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode PDF with custom CMYK colors and visible captions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures PDF colors and captions, and saves the result.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set PDF CMYK background color (C=0, M=0, Y=10, K=0).
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 0, 10, 0);

            // Set PDF CMYK color for the caption displayed below the barcode (C=10, M=0, Y=0, K=0).
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(10, 0, 0, 0);

            // Enable and set the text for the caption displayed above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Above Caption";

            // Enable and set the text for the caption displayed below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Below Caption";

            // Attempt to save the barcode as a PDF file, handling potential evaluation license restrictions.
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to save PDF. Evaluation license may only support Code39 for PDF format.");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
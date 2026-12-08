// Title: Generate Code128 Barcode PDF with CMYK Colors and Caption
// Description: Demonstrates creating a Code128 barcode saved as a PDF with custom CMYK background and caption colors, and a visible caption above the barcode.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and PDF image parameters such as CMYKBackColor and CMYKCaptionAboveColor. Typical use cases include producing printable barcodes with brand‑specific colors and descriptive captions. Developers often need to customize PDF appearance while exporting barcodes.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(20,0,0,0), CMYKCaptionAboveColor=(0,20,0,0). Use nonempty visible captions.
// Tags: code128, barcode, pdf, cmyk, caption, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the Code128 PDF generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode PDF with custom CMYK colors and a visible caption.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set PDF background color using CMYK (Cyan=20, Magenta=0, Yellow=0, Black=0)
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(20, 0, 0, 0);
            // Set caption color above the barcode using CMYK (Cyan=0, Magenta=20, Yellow=0, Black=0)
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(0, 20, 0, 0);

            // Enable and set a visible caption text above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";

            try
            {
                // Save the generated barcode as a PDF file
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if a license is required for PDF export
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("A valid license is required for PDF export of Code128 barcode.");
                }
                else
                {
                    Console.WriteLine($"Error generating barcode: {ex.Message}");
                }
            }
        }
    }
}
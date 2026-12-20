// Title: Generate Code128 barcode PDF with custom CMYK colors
// Description: Demonstrates creating a Code128 barcode and saving it as a PDF with specific CMYK background, bar, and codetext colors.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, showcasing how to configure image PDF parameters such as CMYK colors using the BarcodeGenerator class. Typical use cases include producing printable barcodes with precise color control for branding or printing workflows. Developers often need to adjust PDF output settings to match corporate color standards.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,10,0,0), CMYKBarColor=(0,0,10,0), CMYKCodetextColor=(10,0,0,0).
// Tags: code128, pdf, cmyk, barcode, aspnet, aspnet.barcode, generation, image, color

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode PDF with custom CMYK colors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it to a PDF file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set PDF background color (CMYK)
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 10, 0, 0);
            // Set PDF bar (barcode) color (CMYK)
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 0, 10, 0);
            // Set PDF codetext (human‑readable) color (CMYK)
            generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(10, 0, 0, 0);

            try
            {
                // Save the generated barcode as a PDF file
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during saving
                Console.WriteLine($"Failed to save PDF: {ex.Message}");
            }
        }
    }
}
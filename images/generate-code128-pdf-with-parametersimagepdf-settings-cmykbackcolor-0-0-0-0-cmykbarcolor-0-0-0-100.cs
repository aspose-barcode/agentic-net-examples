// Title: Generate Code128 Barcode PDF with CMYK Colors
// Description: This example creates a PDF file containing a Code128 barcode and applies custom CMYK background and bar colors.
// Category-Description: Demonstrates Aspose.BarCode generation of barcodes in PDF format, focusing on image parameter customization such as CMYK colors. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed when developers need to produce printable barcodes with precise color specifications for branding or printing workflows.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,0,0,0), CMYKBarColor=(0,0,0,100).
// Tags: code128, barcode, pdf, cmyk, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK colors using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode PDF and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize barcode generator with Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Configure PDF CMYK colors: transparent background and full black bars
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 0, 0, 0);
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 0, 0, 100);

            try
            {
                // Save the barcode as a PDF file
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during saving
                Console.WriteLine($"Failed to save PDF: {ex.Message}");
            }
        }
    }
}
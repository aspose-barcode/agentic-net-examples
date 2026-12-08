// Title: Generate Code128 Barcode PDF with Custom CMYK Colors
// Description: Creates a PDF file containing a Code128 barcode and applies custom CMYK background and code text colors.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure PDF-specific image parameters such as CMYK colors. It showcases the use of BarcodeGenerator, EncodeTypes, and PDF image settings to produce printable barcodes. Developers often need to customize barcode appearance for branding or printing requirements, making this pattern common in document automation scenarios.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(5,5,5,0), CMYKCodetextColor=(15,15,15,0).
// Tags: code128, barcode, pdf, cmyk, color, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK background and code text colors using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode PDF and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");
        try
        {
            // Initialize the barcode generator with Code128 symbology and sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Apply CMYK background color (C=5, M=5, Y=5, K=0)
                generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(5, 5, 5, 0);
                // Apply CMYK code text color (C=15, M=15, Y=15, K=0)
                generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(15, 15, 15, 0);

                // Save the generated barcode as a PDF file
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF generated at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine($"Failed to generate PDF barcode: {ex.Message}");
        }
    }
}
// Title: Generate Code128 Barcode PDF with Custom CMYK Colors
// Description: This example creates a Code128 barcode and saves it as a PDF file, applying specific CMYK colors to the barcode bars and the codetext.
// Category-Description: Demonstrates Aspose.BarCode PDF generation with color customization. It uses the BarcodeGenerator class, EncodeTypes enumeration, BarCodeImageFormat, and the Parameters.Image.Pdf properties to set CMYKBarColor and CMYKCodetextColor. Typical use cases include producing print‑ready barcodes with brand‑specific colors for packaging, labels, or documents. Developers working with barcode rendering to PDF often need to control color profiles and output formats.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBarColor=(25,0,25,0), CMYKCodetextColor=(0,25,0,25).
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
    /// Entry point. Generates the barcode, applies CMYK colors, and saves to a PDF file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set custom CMYK colors for the barcode bars and the codetext.
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(25, 0, 25, 0);
            generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(0, 25, 0, 25);

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle potential errors, such as license restrictions.
                Console.WriteLine("Failed to save PDF barcode. Evaluation license may only support Code39 for PDF format.");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
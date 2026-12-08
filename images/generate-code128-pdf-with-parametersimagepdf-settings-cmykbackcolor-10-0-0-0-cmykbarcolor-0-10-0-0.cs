// Title: Generate Code128 PDF with custom CMYK colors
// Description: This example creates a Code128 barcode and saves it as a PDF file, applying specific CMYK background and bar colors.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with image PDF settings. It covers the use of BarcodeGenerator, EncodeTypes, and the Parameters.Image.Pdf API to customize colors for PDF output. Ideal for developers needing to produce printable barcodes with precise color control in CMYK space.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(10,0,0,0), CMYKBarColor=(0,10,0,0).
// Tags: code128, barcode, pdf, cmyk, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode PDF with custom CMYK colors.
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

        // Initialize BarcodeGenerator with Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set PDF background color in CMYK (C=10, M=0, Y=0, K=0)
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(10, 0, 0, 0);
            // Set PDF bar (foreground) color in CMYK (C=0, M=10, Y=0, K=0)
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 10, 0, 0);

            try
            {
                // Save the barcode as a PDF file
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
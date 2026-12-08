// Title: Generate Code128 barcode PDF with custom CMYK colors
// Description: Demonstrates creating a Code128 barcode and saving it as a PDF with specific CMYK background and code text colors.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, showcasing how to configure image parameters such as CMYK colors using the Parameters.Image.Pdf API. Typical use cases include producing print‑ready barcode PDFs with precise color control. Developers often need to set background and text colors for branding or compliance, using classes like BarcodeGenerator, CMYKColor, and BarCodeImageFormat.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,0,20,0), CMYKCodetextColor=(20,0,0,0).
// Tags: code128, pdf, cmyk, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK colors using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, sets CMYK colors, and saves the barcode as a PDF.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize generator with Code128 symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set PDF background color (CMYK) – dark blue shade
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 0, 20, 0);
            // Set PDF code text color (CMYK) – dark red shade
            generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(20, 0, 0, 0);

            try
            {
                // Save barcode as PDF file
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle evaluation license limitation for PDF export
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("Evaluation license does not support PDF export for Code128. Skipping save.");
                }
                else
                {
                    Console.WriteLine($"Error saving PDF: {ex.Message}");
                }
            }
        }
    }
}
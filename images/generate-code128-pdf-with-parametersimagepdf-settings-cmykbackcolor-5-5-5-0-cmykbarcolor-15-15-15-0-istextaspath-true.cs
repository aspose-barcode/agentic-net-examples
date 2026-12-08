// Title: Generate Code128 Barcode PDF with Custom CMYK Colors and Text as Path
// Description: Creates a PDF file containing a Code128 barcode, applying specific CMYK background and bar colors and rendering the barcode text as vector paths.
// Category-Description: This example demonstrates Aspose.BarCode's barcode generation capabilities for PDF output. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters.Image.Pdf settings to customize colors in CMYK space and control text rendering. Typical scenarios include producing print‑ready barcodes with precise color management for packaging, labeling, and marketing materials. Developers working with barcode creation for PDF documents often need to adjust visual attributes such as background, bar colors, and text vectorization, which this sample illustrates.
/// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(5,5,5,0), CMYKBarColor=(15,15,15,0), IsTextAsPath=true.
/// Tags: code128, pdf, cmyk, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code128 barcode PDF with custom CMYK colors and text rendered as paths.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode PDF and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Configure PDF-specific image parameters:
            // - Set a dark gray CMYK background color.
            // - Set a slightly lighter CMYK bar color.
            // - Render the human‑readable text as vector paths for better scaling.
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(5, 5, 5, 0);
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(15, 15, 15, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the evaluation version lacks PDF export for Code128.
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("A full license is required to export Code128 to PDF in evaluation mode.");
                }
                else
                {
                    Console.WriteLine($"Error saving PDF: {ex.Message}");
                }
            }
        }
    }
}
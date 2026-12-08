// Title: Generate Code128 Barcode PDF with Transparent CMYK Background
// Description: Creates a PDF file containing a Code128 barcode and sets the PDF background to transparent using CMYK color values.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure image parameters for PDF output. It showcases the use of BarcodeGenerator, EncodeTypes, and PDF-specific settings such as CMYKBackColor. Developers often need to produce barcodes in PDF documents with custom background colors or transparency for branding and printing workflows.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,0,0,0).
// Tags: code128, barcode, pdf, cmyk, background, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with a transparent CMYK background using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it as a PDF.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Configure the PDF background color to be fully transparent using CMYK values (0,0,0,0).
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 0, 0, 0);

            try
            {
                // Save the generated barcode as a PDF file at the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Report any errors that occur during the save operation.
                Console.WriteLine($"Failed to save PDF: {ex.Message}");
            }
        }
    }
}
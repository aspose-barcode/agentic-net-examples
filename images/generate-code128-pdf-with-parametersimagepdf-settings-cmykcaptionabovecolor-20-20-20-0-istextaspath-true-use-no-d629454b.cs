// Title: Generate Code128 Barcode PDF with Custom Caption and PDF Settings
// Description: This example creates a PDF file containing a Code128 barcode, adds a visible caption above the barcode, and applies custom CMYK color and text‑as‑path options for the PDF output.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for PDF documents, focusing on the BarcodeGenerator class, EncodeTypes enumeration, and PDF image parameters such as CMYKCaptionAboveColor and IsTextAsPath. Typical scenarios include creating printable barcodes with styled captions for packaging, labels, or reports. Developers often need to customize appearance and export format, making this example a reference for similar use cases.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCaptionAboveColor=(20,20,20,0), IsTextAsPath=true. Use nonempty visible captions.
// Tags: code128, barcode, pdf, caption, cmyk, istextaspath, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode PDF with a visible caption
/// and custom PDF image settings using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures caption and PDF parameters,
    /// then saves the result to a PDF file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");

        // Initialize the barcode generator for Code128 with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable the caption above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";

            // Apply PDF‑specific image settings:
            // - Set the CMYK color for the caption (C=20, M=20, Y=20, K=0).
            // - Render text as vector paths for better scaling.
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(20, 20, 20, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            try
            {
                // Save the barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Report any errors that occur during saving.
                Console.WriteLine($"Failed to save PDF: {ex.Message}");
            }
        }
    }
}
// Title: Generate Code128 Barcode PDF with CMYK Colors and Captions
// Description: Creates a PDF file containing a Code128 barcode, applying custom CMYK colors for the bars and the caption below, and shows visible captions above and below the barcode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure PDF-specific image settings, such as CMYK bar and caption colors, and how to enable and customize visible captions. It demonstrates the use of BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and PDF image parameters—common tasks for developers needing high‑quality printable barcodes in PDF documents.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBarColor=(0,30,30,0), CMYKCaptionBelowColor=(30,0,30,0). Use nonempty visible captions.
// Tags: code128, pdf, cmyk, caption, barcode, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK colors and visible captions using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode PDF and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Enable and set the text for the caption displayed above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Enable and set the text for the caption displayed below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";

            // Apply custom CMYK colors for the barcode bars and the caption below when exporting to PDF.
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 30, 30, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(30, 0, 30, 0);

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the exception is related to evaluation mode licensing.
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("A valid license is required to export Code128 to PDF in evaluation mode.");
                }
                else
                {
                    Console.WriteLine($"Error saving PDF: {ex.Message}");
                }
            }
        }
    }
}
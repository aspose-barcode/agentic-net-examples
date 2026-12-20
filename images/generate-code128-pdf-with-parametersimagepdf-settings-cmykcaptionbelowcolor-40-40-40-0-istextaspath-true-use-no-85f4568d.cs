// Title: Generate Code128 Barcode PDF with Custom PDF Settings
// Description: Creates a PDF file containing a Code128 barcode, applying CMYK caption color and rendering text as vector paths, with a visible caption below the barcode.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate a PDF document that contains a barcode. It focuses on the BarcodeGenerator class and its Parameters.Image.Pdf settings, such as CMYKCaptionBelowColor and IsTextAsPath, which are commonly used when developers need high‑quality, printable barcodes with customized visual appearance. Typical use cases include generating shipping labels, product packaging, or any printable media where precise color control and vector text rendering are required.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCaptionBelowColor=(40,40,40,0), IsTextAsPath=true. Use nonempty visible captions.
// Tags: code128, pdf, barcode, generation, aspose.barcode, image.pdf, caption

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom PDF image settings and a visible caption.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode PDF and handles potential licensing limitations.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");

        // Initialize the barcode generator for Code128 with the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Apply PDF‑specific image settings.
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(40, 40, 40, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            // Configure a visible caption displayed below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Attempt to save the barcode as a PDF file.
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle evaluation license restrictions or other errors.
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("Evaluation license limitation: PDF export supports only Code39.");
                }
                else
                {
                    Console.WriteLine($"Error saving PDF: {ex.Message}");
                }
            }
        }
    }
}
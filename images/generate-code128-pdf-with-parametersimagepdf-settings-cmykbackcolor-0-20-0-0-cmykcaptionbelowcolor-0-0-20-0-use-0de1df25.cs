// Title: Generate Code128 Barcode PDF with CMYK Colors and Captions
// Description: Creates a PDF file containing a Code128 barcode, applying CMYK background and caption colors, and displays a visible caption below the barcode.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation for PDF output, focusing on image PDF settings such as CMYK colors and caption visibility. It uses the BarcodeGenerator class together with the Parameters.Image.Pdf API to customize appearance. Typical use cases include generating printable barcodes with brand‑specific colors and descriptive text, a common requirement for inventory, shipping, and labeling solutions.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,20,0,0), CMYKCaptionBelowColor=(0,0,20,0). Use nonempty visible captions.
// Tags: code128, barcode, pdf, cmyk, caption, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Code128 barcode PDF with custom CMYK colors and visible captions using Aspose.BarCode.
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

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable and set a non‑empty caption below the barcode.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption Below";

            // Apply PDF‑specific CMYK colors for background and caption.
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 20, 0, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(0, 0, 20, 0);

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the evaluation license restricts PDF export.
                if (ex.Message.Contains("evaluation"))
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
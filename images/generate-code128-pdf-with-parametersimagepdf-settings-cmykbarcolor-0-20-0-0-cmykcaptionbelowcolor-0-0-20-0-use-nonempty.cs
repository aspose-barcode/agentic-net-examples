// Title: Generate Code128 barcode PDF with custom CMYK colors and visible caption
// Description: Demonstrates creating a Code128 barcode saved as a PDF file, applying specific CMYK colors for the bars and the caption placed below, and showing a non‑empty caption.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, illustrating how to configure image PDF parameters such as CMYKBarColor and CMYKCaptionBelowColor. It uses the BarcodeGenerator class with EncodeTypes, BarCodeImageFormat, and PDF‑specific settings. Developers often need to customize barcode appearance for print workflows, especially when working with CMYK color spaces for accurate color reproduction.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBarColor=(0,20,0,0), CMYKCaptionBelowColor=(0,0,20,0). Use nonempty visible captions.
// Tags: code128, pdf, cmyk, caption, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode PDF with custom CMYK colors and a visible caption.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PDF file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Enable and set a non‑empty caption below the barcode
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Sample Caption";

            // Apply custom CMYK colors for the barcode bars and the caption in the PDF output
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 20, 0, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(0, 0, 20, 0);

            try
            {
                // Save the generated barcode as a PDF file
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Inform the user that a full license may be required for certain formats
                Console.WriteLine("Failed to save PDF. This may require a full license for non‑Code39 formats.");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
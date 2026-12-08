// Title: Generate Code128 Barcode PDF with CMYK Colors and Captions
// Description: Creates a PDF file containing a Code128 barcode, applying custom CMYK colors for the bars and the caption placed above the barcode, and includes visible captions.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure PDF output settings such as CMYK bar and caption colors, enable visible captions, and save the result as a PDF. It showcases key API classes like BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and the Parameters.Image.Pdf color properties. Developers working with barcode rendering to PDF often need to customize colors and add human‑readable text, making this pattern a common requirement.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBarColor=(30,30,0,0), CMYKCaptionAboveColor=(0,30,30,0). Use nonempty visible captions.
// Tags: code128, barcode, pdf, cmyk, caption, aspose.barcode, generation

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
    /// Entry point that creates and saves the barcode PDF.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // -----------------------------------------------------------------
            // Configure PDF-specific CMYK colors for the barcode bars and the caption above.
            // -----------------------------------------------------------------
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(30, 30, 0, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(0, 30, 30, 0);

            // -----------------------------------------------------------------
            // Enable and set the visible caption that appears above the barcode.
            // -----------------------------------------------------------------
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Above Caption";

            // -----------------------------------------------------------------
            // Optionally enable a caption below the barcode as well.
            // -----------------------------------------------------------------
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Below Caption";

            // -----------------------------------------------------------------
            // Attempt to save the generated barcode as a PDF file.
            // -----------------------------------------------------------------
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the evaluation license restricts PDF saving.
                if (ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("A full license is required to save Code128 as PDF in evaluation mode.");
                }
                else
                {
                    Console.WriteLine($"Error saving PDF: {ex.Message}");
                }
            }
        }
    }
}
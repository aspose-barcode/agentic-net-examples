// Title: Generate Code128 Barcode PDF with CMYK Caption Color
// Description: Creates a Code128 barcode saved as a PDF file, applying a CMYK color to the caption displayed below the barcode.
// Category-Description: Demonstrates Aspose.BarCode PDF generation features, focusing on image PDF parameters such as CMYK caption colors. Uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include creating printable barcodes with customized caption styling for marketing or inventory documents.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCaptionBelowColor=(15,25,35,0). Use nonempty visible captions.
// Tags: code128, barcode, pdf, caption, cmyk, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode PDF with customized caption colors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures visible captions, sets CMYK color for the caption below,
    /// and saves the result as a PDF file.
    /// </summary>
    static void Main()
    {
        // Define output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.pdf");

        try
        {
            // Initialize the barcode generator with Code128 symbology and sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Enable and set text for the caption displayed above the barcode
                generator.Parameters.CaptionAbove.Visible = true;
                generator.Parameters.CaptionAbove.Text = "Above Caption";

                // Enable and set text for the caption displayed below the barcode
                generator.Parameters.CaptionBelow.Visible = true;
                generator.Parameters.CaptionBelow.Text = "Below Caption";

                // Apply a CMYK color to the caption below when exporting to PDF
                generator.Parameters.Image.Pdf.CMYKCaptionBelowColor = new CMYKColor(15, 25, 35, 0);

                // Save the generated barcode as a PDF document
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
            }

            // Inform the user where the PDF was saved
            Console.WriteLine($"Barcode PDF saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Handle potential errors, such as licensing restrictions on PDF export
            Console.WriteLine("Failed to save PDF: " + ex.Message);
        }
    }
}
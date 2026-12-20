// Title: Generate Code128 Barcode PDF with CMYK Colors and Visible Caption
// Description: Creates a PDF file containing a Code128 barcode, applying specific CMYK colors for the bars and the caption placed above, and includes a non‑empty visible caption.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure PDF output parameters such as CMYK bar and caption colors, enable visible captions, and save the result as a PDF. It showcases the use of BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and PDF‑specific settings—common tasks for developers needing high‑quality printable barcodes.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBarColor=(20,0,0,0), CMYKCaptionAboveColor=(0,20,0,0). Use nonempty visible captions.
// Tags: code128, barcode, pdf, cmyk, caption, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK colors and a visible caption.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode PDF.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Enable the caption above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";

            // Apply CMYK colors for the barcode bars and the caption in the PDF output.
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(20, 0, 0, 0);
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(0, 20, 0, 0);

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during the save operation.
                Console.WriteLine("Failed to save PDF. Reason: " + ex.Message);
            }
        }
    }
}
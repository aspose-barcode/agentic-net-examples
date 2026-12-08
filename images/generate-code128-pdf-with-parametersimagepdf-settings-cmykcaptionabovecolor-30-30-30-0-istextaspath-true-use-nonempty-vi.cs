// Title: Generate Code128 Barcode PDF with Custom Caption Color and Text Path
// Description: Demonstrates creating a Code128 barcode saved as a PDF, applying a CMYK caption color and rendering text as vector paths.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, showcasing how to configure image‑specific PDF parameters such as CMYK colors and text‑as‑path rendering. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common for developers who need high‑quality printable barcodes with customized appearance.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCaptionAboveColor=(30,30,30,0), IsTextAsPath=true. Use nonempty visible captions.
// Tags: code128, pdf, caption, cmykcolor, istextaspath, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode PDF with custom caption settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode PDF and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Determine output file path
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code128.pdf");

        // Ensure the output directory exists
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Initialize barcode generator with Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Enable and set visible caption above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";

            // Configure PDF‑specific image settings
            generator.Parameters.Image.Pdf.CMYKCaptionAboveColor = new CMYKColor(30, 30, 30, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            // Save the barcode as a PDF file
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Evaluation mode may restrict PDF export to certain symbologies
                Console.WriteLine("Failed to save PDF. This may be due to evaluation license restrictions.");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
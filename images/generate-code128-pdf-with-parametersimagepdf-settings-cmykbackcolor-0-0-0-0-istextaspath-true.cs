// Title: Generate Code128 Barcode PDF with CMYK Transparent Background and Text as Path
// Description: Creates a Code128 barcode and saves it as a PDF file using Aspose.BarCode, configuring the PDF image to have a transparent CMYK background and rendering the barcode text as vector paths.
// Category-Description: This example belongs to the Aspose.BarCode PDF generation category, demonstrating how to customize PDF image parameters such as background color and text rendering. It uses the BarcodeGenerator class together with the Parameters.Image.Pdf property to control PDF output. Developers often need to produce high‑quality printable barcodes with specific color profiles or vector‑based text for scaling without loss.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(0,0,0,0), IsTextAsPath=true.
// Tags: code128, pdf, cmyk, istextaspath, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom PDF image parameters using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it as a PDF.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "Code128.pdf");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
            {
                // Configure PDF image parameters:
                // - Set a fully transparent CMYK background.
                // - Render barcode text as vector paths for better scaling.
                generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 0, 0, 0);
                generator.Parameters.Image.Pdf.IsTextAsPath = true;

                // Attempt to save the generated barcode as a PDF file.
                try
                {
                    generator.Save(outputPath, BarCodeImageFormat.Pdf);
                    Console.WriteLine($"PDF saved to: {outputPath}");
                }
                catch (Exception ex)
                {
                    // Handle errors that occur during the save operation.
                    Console.WriteLine($"Error saving PDF: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            // Handle any unexpected errors that occur during barcode generation.
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}
// Title: Generate Code128 barcode PDF with custom CMYK text color and text-as-path rendering
// Description: This example creates a Code128 barcode and saves it as a PDF file, applying a CMYK text color and rendering the barcode text as vector paths.
// Category-Description: Demonstrates Aspose.BarCode PDF generation settings, focusing on the Parameters.Image.Pdf properties such as CMYKCodetextColor and IsTextAsPath. It shows how to configure barcode appearance for print‑ready PDFs using the BarcodeGenerator class. Useful for developers needing precise color control and vector text rendering in barcode PDFs.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCodetextColor=(0,0,100,0), IsTextAsPath=true.
// Tags: code128, pdf, cmyk, istextaspath, barcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK text color and vector text rendering.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and saves it as a PDF.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.pdf");
        string outputDir = Path.GetDirectoryName(outputPath);

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Initialize the barcode generator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set PDF-specific image parameters:
            // - CMYK text color (C=0, M=0, Y=100, K=0)
            // - Render barcode text as vector paths for better scalability.
            generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(0, 0, 100, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during the save operation.
                Console.WriteLine($"Error saving PDF: {ex.Message}");
            }
        }
    }
}
// Title: Generate Code128 Barcode PDF with CMYK background and text as path
// Description: This example creates a Code128 barcode and saves it as a PDF using Aspose.BarCode, applying a CMYK background color and rendering the barcode text as vector paths.
// Category-Description: This sample belongs to the Aspose.BarCode PDF export and image parameter configuration category. It demonstrates how to use the BarcodeGenerator class together with the Parameters.Image.Pdf settings to customize PDF output, such as background color in CMYK and converting text to paths. Developers working with barcode generation for printable PDFs often need to adjust these settings for print fidelity and licensing considerations.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(10,10,10,0), IsTextAsPath=true.
// Tags: code128, pdf, cmyk, istextaspath, barcode, aspose.barcode, image-parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with specific PDF image parameters using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it to a PDF file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Configure PDF-specific image parameters:
            // - Set a CMYK background color (C=10, M=10, Y=10, K=0).
            // - Render barcode text as vector paths for better scaling.
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(10, 10, 10, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the operation fails due to licensing restrictions.
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("A valid license is required to export Code128 to PDF in evaluation mode.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}
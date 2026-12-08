// Title: Generate Code128 Barcode PDF with CMYK Text Color and Text as Path
// Description: Creates a Code128 barcode saved as a PDF file, applying a CMYK text color and rendering the human‑readable text as vector paths.
// Category-Description: This example belongs to the Aspose.BarCode PDF image generation category. It demonstrates how to configure PDF‑specific image parameters such as CMYKCodetextColor and IsTextAsPath using the Parameters.Image.Pdf API. Developers working with barcode rendering to PDF often need to customize text color, embed fonts, or convert text to paths for better printing quality. The example uses BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and CMYKColor classes.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKCodetextColor=(50,50,50,0), IsTextAsPath=true.
// Tags: code128, pdf, cmyk, istextaspath, barcode, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK text color and text rendered as paths.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it to a PDF file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PDF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize the barcode generator with Code128 symbology and the desired codetext.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Configure PDF‑specific image parameters:
            // - Set the CMYK color for the human‑readable text (C=50, M=50, Y=50, K=0).
            // - Render the text as vector paths instead of fonts for better printing fidelity.
            generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(50, 50, 50, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the operation fails due to evaluation mode restrictions.
                if (ex.Message != null && ex.Message.IndexOf("evaluation", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Console.WriteLine("A full license is required to export Code128 as PDF in evaluation mode.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}
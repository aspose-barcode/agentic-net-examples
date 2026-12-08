// Title: Generate Code128 Barcode PDF with CMYK color and text as path
// Description: Creates a Code128 barcode saved as a PDF file, using CMYK bar color (20,20,20,0) and rendering the human‑readable text as vector paths.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure PDF‑specific image parameters such as CMYK bar color and text rendering. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters.Image.Pdf API to produce high‑quality vector PDFs, a common requirement for print‑ready barcode assets in packaging, labeling, and document workflows.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBarColor=(20,20,20,0), IsTextAsPath=true.
// Tags: code128, pdf, barcode, generation, cmyk, istextaspath, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with specific image parameters.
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

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Configure PDF‑specific image settings:
            // - Set the bar color using CMYK values (20,20,20,0).
            // - Render the human‑readable text as vector paths for better scaling.
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(20, 20, 20, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle potential licensing restrictions or other errors.
                Console.WriteLine("Failed to save PDF. Evaluation license may only support Code39 for PDF format.");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
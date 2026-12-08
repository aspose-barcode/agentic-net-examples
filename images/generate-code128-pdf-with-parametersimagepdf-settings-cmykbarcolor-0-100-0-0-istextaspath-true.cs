// Title: Generate Code128 barcode PDF with custom CMYK color and text as path
// Description: Demonstrates creating a Code128 barcode and exporting it to a PDF file while customizing the bar color using CMYK values and rendering the human‑readable text as vector paths.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on PDF image output customization. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters.Image.Pdf properties to control color and text rendering. Typical use cases include producing print‑ready barcodes with precise color management and scalable text for high‑quality documents. Developers often need to adjust PDF export settings such as CMYKBarColor and IsTextAsPath when integrating barcodes into marketing or packaging materials.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBarColor=(0,100,0,0), IsTextAsPath=true.
// Tags: code128, pdf, barcode, generation, cmyk, istextaspath, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode and saves it as a PDF
/// with custom CMYK bar color and text rendered as vector paths.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.pdf");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Configure PDF image parameters:
            // - Set the bar color using CMYK values (Cyan=0, Magenta=100, Yellow=0, Black=0).
            // - Render the human‑readable text as vector paths for better scalability.
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 100, 0, 0);
            generator.Parameters.Image.Pdf.IsTextAsPath = true;

            try
            {
                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode PDF saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the operation fails due to licensing.
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("PDF export requires a valid Aspose.BarCode license for Code128.");
                }
                else
                {
                    Console.WriteLine($"Error generating PDF: {ex.Message}");
                }
            }
        }
    }
}
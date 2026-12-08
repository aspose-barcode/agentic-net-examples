// Title: Generate Code128 Barcode PDF with CMYK Colors
// Description: This example creates a Code128 barcode and saves it as a PDF file, applying custom CMYK background and bar colors.
// Category-Description: Demonstrates Aspose.BarCode generation of PDF images, focusing on the Parameters.Image.Pdf settings. It shows how to configure CMYK colors for both background and bars using the CMYKColor struct, a common requirement for print-ready barcodes. Developers working with barcode rendering for print media often need to adjust color profiles, and this snippet illustrates the typical API usage with BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBackColor=(5,5,5,0), CMYKBarColor=(15,15,15,0).
// Tags: code128, barcode, pdf, cmyk, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with custom CMYK colors using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode PDF and handles possible exceptions.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
            {
                // Set the PDF background color using CMYK values (C=5, M=5, Y=5, K=0).
                generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(5, 5, 5, 0);
                // Set the PDF bar (foreground) color using CMYK values (C=15, M=15, Y=15, K=0).
                generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(15, 15, 15, 0);

                // Save the generated barcode as a PDF file.
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
        }
        // Specific exception for Aspose.BarCode licensing or evaluation issues.
        catch (BarCodeException ex)
        {
            Console.WriteLine("Failed to save PDF due to evaluation license restrictions: " + ex.Message);
        }
        // General exception handling for any other errors.
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
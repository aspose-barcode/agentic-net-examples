// Title: Generate Code128 Barcode PDF with CMYK Bar and Codetext Colors
// Description: This example creates a PDF file containing a Code128 barcode and demonstrates how to customize the bar and codetext colors using CMYK values.
// Category-Description: Demonstrates Aspose.BarCode generation of PDF images, focusing on the Parameters.Image.Pdf settings. It shows how to set CMYKBarColor and CMYKCodetextColor for precise color control, a common requirement when integrating barcodes into print-ready documents. Developers working with barcode rendering, PDF output, and color management will find this pattern useful.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: CMYKBarColor=(25,25,0,0), CMYKCodetextColor=(0,25,25,0).
// Tags: code128, barcode, pdf, cmyk, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code128 barcode PDF with custom CMYK colors using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode PDF and saves it to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PDF file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.pdf");

        // Initialize the barcode generator with Code128 symbology and sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the CMYK color for the barcode bars (C=25, M=25, Y=0, K=0).
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(25, 25, 0, 0);
            // Set the CMYK color for the barcode codetext (C=0, M=25, Y=25, K=0).
            generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(0, 25, 25, 0);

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
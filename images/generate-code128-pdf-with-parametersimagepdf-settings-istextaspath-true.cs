// Title: Generate Code128 Barcode PDF with Text Rendered as Vector Paths
// Description: This example creates a PDF file that contains a Code128 barcode. The barcode text is stored as vector paths (IsTextAsPath=true) to ensure high‑quality rendering and better scalability.
// Category-Description: Demonstrates Aspose.BarCode generation of PDF images using the Image.Pdf settings. It highlights the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce printable barcodes. Developers often need to customize PDF output, such as rendering text as paths for crisp printing, and this snippet shows the typical pattern for such scenarios.
// Prompt: Generate a Code128 PDF with Parameters.Image.Pdf settings: IsTextAsPath=true.
// Tags: code128, pdf, barcode, generation, image, pdfoptions, istextaspath, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode PDF with text rendered as vector paths.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, generates the barcode, and saves it as a PDF.
    /// </summary>
    static void Main()
    {
        // Determine a temporary folder for the output file
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        // Ensure the directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the resulting PDF
        string outputPath = Path.Combine(outputDir, "Code128.pdf");
        try
        {
            // Initialize the generator with Code128 symbology and sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Configure PDF image options: render barcode text as vector paths
                generator.Parameters.Image.Pdf.IsTextAsPath = true;

                // Save the barcode as a PDF file
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
            }

            Console.WriteLine($"Barcode PDF generated successfully at: {outputPath}");
        }
        catch (BarCodeException ex)
        {
            // Handle Aspose.BarCode specific errors (e.g., evaluation limitations)
            Console.WriteLine("Failed to generate PDF barcode: " + ex.Message);
            Console.WriteLine("Evaluation version may only allow Code39 for PDF output.");
        }
        catch (Exception ex)
        {
            // Handle any other unexpected errors
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
    }
}
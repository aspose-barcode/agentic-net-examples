// Title: Generate a Code128 barcode saved as CMYK TIFF for print‑ready output
// Description: Demonstrates how to configure Aspose.BarCode to produce a TIFF image in CMYK color space, suitable for high‑quality printing.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image parameter settings (CMYK colors) to create print‑ready barcode files. Developers often need to output barcodes in specific color spaces (e.g., CMYK) for professional printing workflows, and this snippet shows the typical API calls for such scenarios.
// Prompt: Configure the generator to output TIFF in CMYK color space for print‑ready files.
// Tags: code128, generation, tiff, cmyk, barcodegenerator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a CMYK TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures CMYK colors, and saves the barcode.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated barcode file
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeCMYK");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "barcode_cmyk.tif");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set CMYK colors for a print‑ready image: white background, black bars, and black text
            generator.Parameters.Image.Pdf.CMYKBackColor = new CMYKColor(0, 0, 0, 0);      // White background
            generator.Parameters.Image.Pdf.CMYKBarColor = new CMYKColor(0, 0, 0, 100);    // Black bars
            generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(0, 0, 0, 100); // Black text

            // Save the barcode as a TIFF image using the CMYK color space
            generator.Save(outputPath, BarCodeImageFormat.TiffInCmyk);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
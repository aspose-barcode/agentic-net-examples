// Title: PDF417 Barcode with Bar Width Reduction at 600 DPI
// Description: Demonstrates generating a dense PDF417 barcode, applying bar width reduction, and saving it as a PNG at 600 dpi.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure high‑resolution output, adjust module size, and enable BarWidthReduction for dense PDF417 symbology. It highlights key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which developers commonly use when creating printable barcodes for packaging, shipping labels, or secure documents.
// Prompt: Enable BarWidthReduction to improve readability of dense PDF417 barcodes at 600 dpi output.
// Tags: pdf417, barwidthreduction, resolution, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a PDF417 barcode with bar width reduction applied and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a high‑resolution PDF417 barcode, configures its appearance,
    /// and writes the resulting image to a temporary file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine a temporary file path for the output image.
        string outputPath = Path.Combine(Path.GetTempPath(), "Pdf417BarWidthReduction.png");

        // Initialize the barcode generator with PDF417 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample dense data for PDF417 barcode to test bar width reduction"))
        {
            // Set the output resolution to 600 dpi for high‑quality rendering.
            generator.Parameters.Resolution = 600f;

            // Adjust the module (X) dimension to 2 pixels to control overall barcode size.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable bar width reduction (4 pixels) to improve readability of dense barcodes.
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 4f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"PDF417 barcode saved to: {outputPath}");
    }
}
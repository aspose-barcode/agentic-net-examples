// Title: Left-aligned Code128 barcode with auto-scaling for narrow column layout
// Description: Demonstrates how to left‑align human‑readable text, enable automatic scaling, and generate a high‑resolution PNG suitable for narrow column printing.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to customize text alignment, auto‑size mode, and image dimensions. Developers often need to produce compact barcodes for reports, labels, or columnar layouts where space is limited, requiring precise control over text positioning and scaling.
// Prompt: Align barcode text to left, enable automatic scaling, and generate image suitable for narrow column layout.
// Tags: code128, text-alignment, auto-scaling, png, barcodegenerator, encodetypes, barcodelibrary

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Code128 barcode with left‑aligned text, automatic scaling, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, configures the barcode generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the output image
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "NarrowColumnBarcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Align human‑readable text to the left side of the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Left;

            // Enable automatic scaling to fit a narrow column layout
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;
            generator.Parameters.ImageWidth.Pixels = 200f; // narrow width in pixels
            generator.Parameters.Resolution = 300f; // high‑resolution output (dpi)

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine("Barcode image saved to: " + outputPath);
    }
}
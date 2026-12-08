// Title: Save Han Xin barcode as GIF with limited color palette
// Description: Demonstrates generating a Han Xin barcode and saving it as a GIF image suitable for web use with a restricted 256‑color palette.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to create 2‑D barcodes (Han Xin) using the BarcodeGenerator class, configure encoding options, and export the result to a GIF format. Typical use cases include embedding compact, high‑density barcodes in web pages or emails where a limited color palette is required. Developers often need to adjust colors, error correction levels, and image formats to meet web‑friendly constraints.
// Prompt: Save Han Xin barcode as GIF image with limited color palette for web use.
// Tags: hanxin, barcode, generation, gif, color-palette, aspose.barcode, aspose.drawing, image-format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Han Xin barcode and saves it as a GIF image with a limited color palette.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output folder, configures the barcode generator,
    /// and writes the resulting GIF file to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Prepare the output directory where the GIF will be stored.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "HanXin.gif");

        // Create a BarcodeGenerator for the Han Xin symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Optional: set the error correction level to improve readability.
            generator.Parameters.Barcode.HanXin.ErrorLevel = HanXinErrorLevel.L2;

            // Use the automatic encoding mode (default) for optimal data representation.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;

            // Define black foreground and white background colors for a classic GIF palette.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the barcode as a GIF image, which automatically limits the palette to 256 colors.
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}
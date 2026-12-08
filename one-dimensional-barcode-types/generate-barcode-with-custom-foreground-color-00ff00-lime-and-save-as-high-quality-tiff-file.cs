// Title: Generate a Code128 barcode with lime foreground and save as high‑resolution TIFF
// Description: Demonstrates creating a Code128 barcode, applying a custom lime foreground color, and exporting it as a 300 dpi TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as resolution and bar color using the BarcodeGenerator class. Typical use cases include producing high‑quality printable barcodes for inventory, shipping, or product labeling. Developers often need to customize appearance and output format, leveraging classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Generate a barcode with custom foreground color #00FF00 (lime) and save as a high‑quality TIFF file.
// Tags: code128, barcode generation, tiff, aspose.barcode, aspose.drawing, color customization

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with a custom lime foreground color
/// and saving it as a high‑resolution TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, sets resolution and color,
    /// saves the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output TIFF file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode_lime.tiff");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the image resolution to 300 DPI for high‑quality output.
            generator.Parameters.Resolution = 300f;

            // Apply a custom lime foreground color (ARGB: 255, 0, 255, 0).
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.FromArgb(255, 0, 255, 0);

            // Save the generated barcode as a TIFF image using the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
// Title: Generate Compact PDF417 Barcode and Save as PNG
// Description: Demonstrates how to enable the PDF417 Truncate (compact) mode, generate a barcode, and save it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and Pdf417 parameters to customize barcode output. Developers often need to create compact PDF417 barcodes for space‑constrained applications, and this snippet shows the typical steps: configure parameters, generate, and export to an image format.
// Prompt: Set PDF417 Truncate property true to enable compact mode, generate barcode, and output PNG file.
// Tags: pdf417, truncate, compact, png, barcode, generation, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a compact PDF417 barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CompactPdf417.png");

        // Initialize the barcode generator for PDF417 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample Text"))
        {
            // Enable compact mode by setting the Truncate property to true.
            generator.Parameters.Barcode.Pdf417.Truncate = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
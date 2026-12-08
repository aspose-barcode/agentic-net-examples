// Title: Generate Compact PDF417 barcode with custom XDimension
// Description: Creates a compact PDF417 barcode with payload "Compact123", sets the XDimension to 5 pixels, and saves the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure barcode parameters such as XDimension and truncation for PDF417 symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed by developers to produce high‑density barcodes for labeling, inventory, and document encoding scenarios.
// Prompt: Generate a Compact PDF417 barcode with payload "Compact123" and XDimension set to 5 pixels, saving as CompactPdf417XDim5.png.
// Tags: pdf417, barcode generation, png, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a compact PDF417 barcode with a custom XDimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "CompactPdf417XDim5.png";

        // Initialize the barcode generator with PDF417 symbology and the desired payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Compact123"))
        {
            // Set the XDimension to 5 pixels (controls module width).
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Enable compact mode by truncating the barcode (removes unnecessary rows/columns).
            generator.Parameters.Barcode.Pdf417.Truncate = true;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved barcode image.
        Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputPath)}");
    }
}
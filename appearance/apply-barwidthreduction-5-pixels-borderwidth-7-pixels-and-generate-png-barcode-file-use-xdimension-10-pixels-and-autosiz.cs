// Title: Generate Code128 PNG barcode with custom dimensions and border
// Description: Demonstrates how to create a Code128 barcode, set XDimension, BarWidthReduction, and border width, and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode appearance using the BarcodeGenerator class. It covers setting dimensional properties, border styling, and exporting to common image formats. Developers often use these APIs to produce barcodes that meet specific layout requirements for packaging, labeling, or inventory systems.
// Prompt: Apply BarWidthReduction 5 pixels, Border.Width 7 pixels, and generate PNG barcode file. Use XDimension 10 pixels and AutoSizeMode.None.
// Tags: code128, barcode, png, xdimension, barwidthreduction, border, aspnet, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with custom size and border settings,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Configures barcode parameters and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Disable automatic sizing; we will define dimensions manually.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X-dimension (module width) to 10 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Reduce the width of each bar by 5 pixels for a tighter appearance.
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 5f;

            // Make the border visible and set its width to 7 pixels.
            generator.Parameters.Border.Visible = true;
            generator.Parameters.Border.Width.Pixels = 7f;

            // Save the configured barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
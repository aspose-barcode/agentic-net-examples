// Title: Customize barcode colors and save as TIFF
// Description: Demonstrates how to set the barcode bar color to Maroon and the code text color to Navy using Aspose.BarCode, then save the image as a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, BarcodeParameters, and CodeTextParameters to customize visual aspects of a barcode. Typical use cases include branding, visual consistency, and meeting design guidelines for printed materials. Developers often need to adjust colors, fonts, and output formats when integrating barcodes into documents or labels.
// Prompt: Customize barcode by setting BarcodeParameters.BarColor Maroon and CodeTextParameters.Color Navy, save TIFF.
// Tags: barcode, code128, color-customization, tiff, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with custom colors and saves it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a barcode, applies color customizations, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "custom_barcode.tiff");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the barcode bars to Maroon.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Maroon;

            // Set the human‑readable code text to Navy.
            generator.Parameters.Barcode.CodeTextParameters.Color = Aspose.Drawing.Color.Navy;

            // Save the generated barcode as a TIFF image.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
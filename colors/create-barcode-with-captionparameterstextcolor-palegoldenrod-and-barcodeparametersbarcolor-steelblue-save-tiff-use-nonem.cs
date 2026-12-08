// Title: Generate a Code128 barcode with colored caption and save as TIFF
// Description: This example creates a Code128 barcode, applies a SteelBlue bar color and a PaleGoldenrod caption text color, adds a visible caption above the barcode, and saves the result as a TIFF image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with custom visual styling. The example uses BarcodeGenerator, BarcodeParameters, and CaptionParameters to modify bar and caption colors, enable a visible caption, and output the image in TIFF format. Ideal for developers needing to produce branded or color‑coded barcodes for print or digital media.
// Prompt: Create barcode with CaptionParameters.TextColor PaleGoldenrod and BarcodeParameters.BarColor SteelBlue, save TIFF. Use a nonempty visible caption.
// Tags: code128, barcode, caption, color, tiff, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creating a barcode with custom colors and a visible caption, then saving it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.tiff");

        // Ensure the target directory exists; create it if necessary
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Initialize the barcode generator with Code128 symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the barcode bar color to SteelBlue
            generator.Parameters.Barcode.BarColor = Color.SteelBlue;

            // Configure a visible caption positioned above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            generator.Parameters.CaptionAbove.TextColor = Color.PaleGoldenrod;

            // Save the generated barcode image as a TIFF file
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
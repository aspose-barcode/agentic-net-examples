// Title: Generate a high‑resolution 600 dpi Code128 barcode with caption using Document font units
// Description: Demonstrates creating a Code128 barcode, setting a 600 dpi resolution, and adding a caption whose font size is specified in Document units (1/300 inch). The barcode is saved as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as resolution, X‑dimension, and caption styling. It showcases key API classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which developers commonly use to produce high‑quality barcodes for printing, labeling, and digital media.
// Prompt: Use Unit.Document for FontUnit of barcode caption, then produce high‑resolution 600 dpi PNG output.
// Tags: code128, barcode generation, png, high resolution, fontunit, caption

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode with a caption, using Document units for the caption font size,
/// and saves the result as a high‑resolution 600 dpi PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode,
    /// and writes the PNG file to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_600dpi.png");
        string dir = Path.GetDirectoryName(outputPath);

        // Ensure the output directory exists
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the image resolution to 600 dots per inch for high‑quality output
            generator.Parameters.Resolution = 600f;

            // Enable and configure the caption displayed above the barcode
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Sample Caption";
            generator.Parameters.CaptionAbove.Font.FamilyName = "Helvetica";

            // Specify the font size using Document units (1/300 inch). 12 Document units = 12/300 inch.
            generator.Parameters.CaptionAbove.Font.Size.Document = 12f;

            // Optionally adjust the X dimension (module width) of the barcode in millimeters
            generator.Parameters.Barcode.XDimension.Millimeters = 0.5f;

            // Save the generated barcode as a PNG image with the configured resolution
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
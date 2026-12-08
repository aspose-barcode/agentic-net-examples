// Title: Set Caption Font for Aztec Barcode using Aspose.BarCode
// Description: Demonstrates generating an Aztec barcode with a custom caption font (Times New Roman, size 9) and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes with branded captions. Typical use cases include adding company branding or product information to barcodes for packaging, inventory, or marketing. Developers often need to customize caption visibility, text, and font to meet branding guidelines.
// Prompt: Define caption font as Times New Roman, size 9, for all generated Aztec barcodes to match branding.
// Tags: aztec, barcode, caption, font, times new roman, size 9, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates an Aztec barcode with a custom caption font and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary output folder, configures the barcode generator,
    /// sets the caption font to Times New Roman size 9, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output file.
        string outputDir = Path.Combine(Path.GetTempPath(), "AztecDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "AztecBarcode.png");

        // Initialize the barcode generator for Aztec symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, "Hello World"))
        {
            // Enable the caption above the barcode and set its text.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Brand Caption";

            // Configure the caption font to Times New Roman, size 9 points.
            generator.Parameters.CaptionAbove.Font.FamilyName = "Times New Roman";
            generator.Parameters.CaptionAbove.Font.Size.Point = 9f;

            // Save the barcode image as PNG to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}
// Title: Generate Code128 barcode with left-aligned main text and bottom caption
// Description: Demonstrates how to create a Code128 barcode where both the barcode's own text and a custom bottom caption are visible and left‑aligned.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on text and caption formatting. It showcases the use of BarcodeGenerator, CodeTextParameters, and CaptionBelow settings to control visibility, alignment, and styling of barcode text. Developers often need these APIs to produce readable barcodes with additional descriptive captions for labeling, packaging, or inventory systems.
// Prompt: Create barcodes where both main text and bottom caption are visible, each aligned left for consistency.
// Tags: code128, barcode, caption, text-alignment, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with visible, left‑aligned main text and a custom bottom caption.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures text and caption alignment, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output image
        string outputDir = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the generated barcode image
        string barcodePath = Path.Combine(outputDir, "BarcodeWithCaption.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Ensure the main barcode text appears below the bars and is left‑aligned
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Left;

            // Configure the bottom caption: make it visible, set its text, and align it left
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";
            generator.Parameters.CaptionBelow.Alignment = TextAlignment.Left;

            // Optional: increase the caption font size for better readability
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;

            // Save the barcode image as PNG
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {barcodePath}");
    }
}
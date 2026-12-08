// Title: Generate Code128 barcode with centered text and right-aligned caption, saved as PNG
// Description: Demonstrates creating a Code128 barcode, centering the barcode text, adding a visible caption above the barcode, aligning the caption to the right, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class along with EncodeTypes, BarCodeImageFormat, and text parameter settings. Typical use cases include producing barcodes with customized text alignment and captions for labeling, inventory, and packaging applications. Developers often need to control text placement and caption visibility when integrating barcodes into graphics or documents.
// Prompt: Create a barcode, set CodeTextParameters.Alignment to Center and CaptionAbove.Alignment to Right, then save PNG. Use a nonempty visible caption.
// Tags: barcode, code128, text-alignment, caption, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Contains the entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode with centered code text, adds a right-aligned caption above, and saves the image as PNG.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Center the barcode's own text (code text) within the barcode image.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;

            // Make the caption above the barcode visible.
            generator.Parameters.CaptionAbove.Visible = true;

            // Set the caption text to a non‑empty value.
            generator.Parameters.CaptionAbove.Text = "Sample Caption";

            // Align the caption to the right side of the barcode image.
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Right;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
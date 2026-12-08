// Title: Generate Code128 Barcode with Custom Font and Centered Text
// Description: This example creates a Code128 barcode, sets the human‑readable text to Arial 12 pt, positions it below the bars, and centers it.
// Category-Description: Demonstrates Aspose.BarCode generation features, focusing on barcode appearance customization. It uses the BarcodeGenerator class with EncodeTypes, CodeLocation, and TextAlignment to control text font, size, placement, and alignment. Typical use cases include creating labeled product barcodes, receipts, and inventory tags where readable text must be styled and positioned consistently. Developers often need to adjust font properties and text alignment to meet branding or regulatory requirements.
// Prompt: Adjust barcode text font to Arial, size 12 pt, and center the text beneath the bars.
// Tags: barcode symbology, code128, text formatting, font, alignment, image output, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a Code128 barcode image with customized text appearance.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a barcode, applies Arial 12 pt font to the code text, positions the text below the bars,
    /// centers it, and saves the result as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // The data to encode in the barcode.
        string codeText = "1234567890";

        // Create a BarcodeGenerator for Code128 with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the human‑readable text font to Arial, 12 pt.
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Arial";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

            // Position the text below the barcode bars and center it horizontally.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
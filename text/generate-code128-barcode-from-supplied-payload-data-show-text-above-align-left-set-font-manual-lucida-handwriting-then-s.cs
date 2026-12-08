// Title: Generate Code128 Barcode with Custom Caption and Font, Save as PNG
// Description: This example creates a Code128 barcode from a payload string, displays the human‑readable text above the barcode left‑aligned using the Lucida Handwriting font, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting EncodeTypes, customizing caption appearance, adjusting font settings, and exporting to common image formats. Ideal for developers needing to embed barcodes in labels, receipts, or reports where visual text alignment and font control are required.
// Prompt: Generate a Code128 barcode from supplied payload data, show text above, align left, set font Manual Lucida Handwriting, then save PNG.
// Tags: code128, barcode, generation, png, caption, font, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a custom caption and font,
/// then saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the barcode, configures caption and font, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Payload to encode in the barcode
        string payload = "1234567890";

        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 with the specified payload
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // ------------------------------------------------------------
            // Configure caption (human‑readable text) displayed above barcode
            // ------------------------------------------------------------
            generator.Parameters.CaptionAbove.Visible = true;                     // Make caption visible
            generator.Parameters.CaptionAbove.Text = payload;                     // Set caption text to the payload
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Left;    // Align caption to the left
            generator.Parameters.CaptionAbove.Font.FamilyName = "Lucida Handwriting"; // Use specified font family
            generator.Parameters.CaptionAbove.Font.Size.Point = 12f;             // Set font size

            // ------------------------------------------------------------
            // Configure barcode text font (the text printed inside/under the barcode)
            // ------------------------------------------------------------
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual; // Use manual font mode
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Lucida Handwriting";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

            // ------------------------------------------------------------
            // Save the generated barcode image as PNG
            // ------------------------------------------------------------
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
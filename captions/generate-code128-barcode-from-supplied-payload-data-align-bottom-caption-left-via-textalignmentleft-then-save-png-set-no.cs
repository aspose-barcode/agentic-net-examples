// Title: Generate Code128 barcode with left-aligned caption and save as PNG
// Description: Creates a Code128 barcode from input data, adds a visible caption below the barcode aligned to the left, and saves the result as a PNG image.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode for .NET. It demonstrates how to configure barcode parameters such as caption visibility, text, and alignment using the BarcodeGenerator class. Developers commonly use these APIs to create custom barcodes with additional textual information for labeling, inventory, and packaging applications.
// Prompt: Generate a Code128 barcode from supplied payload data, align bottom caption left via TextAlignment.Left, then save PNG. Set nonempty visible caption text.
// Tags: code128, barcode, generation, caption, png, aspose.barcode, aspose.barcode.generation, textalignment

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a left‑aligned caption and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts an optional payload argument, configures caption settings, and writes the barcode image.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument is used as the barcode payload if provided.</param>
    static void Main(string[] args)
    {
        // Use the first command‑line argument as payload; fall back to a default value if none is supplied.
        string payload = args.Length > 0 ? args[0] : "1234567890";

        // Text to display as a caption below the barcode.
        string captionText = "Sample Caption";

        // Output file name for the generated PNG image.
        string outputFile = "code128.png";

        // Create a BarcodeGenerator for Code128 with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Make the caption visible.
            generator.Parameters.CaptionBelow.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionBelow.Text = captionText;

            // Align the caption to the left side.
            generator.Parameters.CaptionBelow.Alignment = TextAlignment.Left;

            // Save the barcode image as a PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}
// Title: Generate Code128 barcode with caption and save as PNG
// Description: Demonstrates creating a Code128 barcode, positioning human‑readable text above the symbol, adding a bottom caption, and exporting the result to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using BarcodeGenerator, CodeTextParameters, and CaptionBelow. Typical use cases include labeling products, documents, or assets where both machine‑readable and human‑readable information are required. Developers often need to adjust text location, add captions, and choose image formats for integration into applications.
// Prompt: Generate a Code128 barcode from supplied payload data, set text location above and bottom caption "Details" visible, then save PNG.
// Tags: code128, barcode generation, caption, png, aspose.barcode, codetextparameters, captionbelow

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode with a caption and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures text location and caption, and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Build a temporary file path for the resulting PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.png");

        // Create a BarcodeGenerator for Code128 using the supplied payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Position the human‑readable text above the barcode symbol.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Above;

            // Enable and set the bottom caption text.
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Details";

            // Render and save the barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
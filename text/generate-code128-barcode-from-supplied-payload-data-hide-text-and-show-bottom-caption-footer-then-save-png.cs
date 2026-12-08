// Title: Generate Code128 barcode with hidden text and bottom caption
// Description: This example creates a Code128 barcode, hides the default human‑readable text, adds a custom caption below the barcode, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features such as setting symbology, customizing text visibility, and adding captions. It uses the BarcodeGenerator, EncodeTypes, and related parameter classes to produce barcodes for labeling, inventory, and packaging scenarios. Developers often need to tailor barcode appearance, hide default text, and add custom annotations, which this example illustrates.
// Prompt: Generate a Code128 barcode from supplied payload data, hide text and show bottom caption "Footer", then save PNG.
// Tags: code128, barcode, hide-text, caption, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with hidden text, a bottom caption, and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Payload data to encode in the barcode
        string payload = "1234567890";

        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Hide the default human‑readable text displayed under the barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Enable and set a custom caption below the barcode
            generator.Parameters.CaptionBelow.Visible = true;
            generator.Parameters.CaptionBelow.Text = "Footer";

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
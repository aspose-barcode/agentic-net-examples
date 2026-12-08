// Title: Generate Code128 barcode with right-aligned text and custom spacing
// Description: Creates a Code128 barcode from a payload, places the human‑readable text below the bars, aligns it to the right, adds 40 px spacing, and saves the image as PNG.
// Category-Description: This example demonstrates basic barcode generation using Aspose.BarCode, focusing on Code128 symbology. It showcases the BarcodeGenerator class together with EncodeTypes, CodeTextParameters, and BarCodeImageFormat to customize text placement, alignment, and spacing—common tasks when creating labels, inventory tags, or shipping documents. Developers often need to adjust code‑text appearance and export the result to image formats such as PNG.
// Prompt: Generate a Code128 barcode from supplied payload data, show text below, align right, increase spacing to 40 pixels, then save PNG. Keep CodeText visible below the bars.
// Tags: code128, barcode, generation, png, aspose.barcode, codetext, alignment, spacing

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with customized code‑text appearance and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures text location, alignment, spacing, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Payload to encode in the barcode
        string payload = "1234567890";

        // Destination file path for the generated PNG image
        string outputPath = "code128.png";

        // Initialize the generator with Code128 symbology and the payload
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Show the human‑readable code text below the barcode bars
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Align the code text to the right side of the barcode
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Right;

            // Set the spacing between the barcode and the code text to 40 pixels
            generator.Parameters.Barcode.CodeTextParameters.Space.Pixels = 40f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
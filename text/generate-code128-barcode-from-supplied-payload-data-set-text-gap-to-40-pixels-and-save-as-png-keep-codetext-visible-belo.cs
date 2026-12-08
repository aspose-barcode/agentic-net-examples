// Title: Generate Code128 Barcode with Text Gap and Save as PNG
// Description: Creates a Code128 barcode from a given payload, positions the human‑readable text below the bars, sets a 40‑pixel gap between the barcode and the text, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure barcode appearance using the BarcodeGenerator class. It covers setting symbology, adjusting CodeText parameters such as location and spacing, and exporting the result to common image formats. Developers working with barcode creation for labeling, packaging, or inventory systems often need to customize text placement and spacing to meet design requirements.
// Prompt: Generate a Code128 barcode from supplied payload data, set text gap to 40 pixels, and save as PNG. Keep CodeText visible below the bars.
// Tags: code128, barcode, generation, textgap, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode, customizing text placement and spacing, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Position the human‑readable text below the barcode bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Set a 40‑pixel gap between the barcode and the text.
            generator.Parameters.Barcode.CodeTextParameters.Space.Pixels = 40;

            // Save the generated barcode as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
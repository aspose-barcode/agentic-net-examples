// Title: Generate Code128 barcode with right-aligned text and save as PNG
// Description: Creates a Code128 barcode from a given payload, positions the human‑readable text below the bars and aligns it to the right, then writes the image to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure barcode appearance using the BarcodeGenerator class. It covers setting code text location, alignment, and exporting to common image formats. Developers working with barcode creation for labeling, inventory, or shipping often need to customize text placement and output format, and this snippet shows the essential API calls.
// Prompt: Generate a Code128 barcode from supplied payload data, align text right via TextAlignment.Right, then save as PNG. Keep CodeText visible below the bars.
// Tags: code128,barcode,generation,textalignment,right,output-png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with right‑aligned text and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures text placement, and saves the result.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 using the supplied payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Place the human‑readable code text below the barcode bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Align the code text to the right side of the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Right;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
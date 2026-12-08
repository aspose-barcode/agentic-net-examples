// Title: Generate Code128 barcode with left-aligned text and save as PNG
// Description: This example creates a Code128 barcode from a given payload, positions the human‑readable text below the bars, aligns it to the left, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. Typical use cases include creating product labels, shipping tags, or inventory codes where Code128 symbology is required. Developers often need to customize code text placement and alignment before exporting to common image formats such as PNG.
// Prompt: Generate a Code128 barcode from supplied payload data, align text left via TextAlignment.Left, then save as PNG. Keep CodeText visible below the bars.
// Tags: code128, barcode generation, png, aspose.barcode, aspose.barcode.generation, textalignment, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, aligns the code text to the left,
/// and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "Sample123";

        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.png");

        // Create a BarcodeGenerator for Code128 using the specified payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Place the human‑readable code text below the barcode bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Align the code text to the left side.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Left;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
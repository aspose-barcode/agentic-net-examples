// Title: Generate Code128 Barcode and Save as PNG with Centered Text
// Description: This example creates a Code128 barcode from a given payload, positions the human‑readable text centered below the bars, and writes the image to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting symbology (EncodeTypes), configuring CodeText appearance (CodeLocation, TextAlignment), and exporting to common image formats (BarCodeImageFormat). Typical for developers who need to embed barcodes in labels, invoices, or inventory systems, showing how to customize text placement and alignment.
// Prompt: Generate a Code128 barcode from supplied payload data, align text center using TextAlignment.Center, and save as PNG. Keep CodeText visible below the bars.
// Tags: code128, barcode generation, png, aspose.barcode, aspose.barcode.generation, textalignment, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, centers the human‑readable text below the bars,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.png");

        // Create a BarcodeGenerator for Code128 using the supplied payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Position the human‑readable code text below the barcode bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Align the code text to the center of the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Center;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
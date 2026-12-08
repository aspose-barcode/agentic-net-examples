// Title: Generate Code128 Barcode with Text Below and Save as PNG
// Description: Creates a Code128 barcode from a given payload, displays the human‑readable text below the bars, disables text wrapping, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure barcode appearance using the BarcodeGenerator class. It covers setting the code text location, adjusting text wrapping, and exporting the result to common image formats. Developers working with barcode creation for labeling, inventory, or shipping often need to customize text placement and output format, making this a typical use case for the EncodeTypes, CodeLocation, and BarCodeImageFormat APIs.
// Prompt: Generate a Code128 barcode from supplied payload data, show text below and disable NoWrap for text, then save PNG. Keep CodeText visible below the bars.
// Tags: code128, barcode, generation, text-below, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode, configuring text display, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Create a BarcodeGenerator for Code128 with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Position the human‑readable text below the barcode bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Ensure the text does not wrap onto multiple lines.
            generator.Parameters.Barcode.CodeTextParameters.NoWrap = false;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
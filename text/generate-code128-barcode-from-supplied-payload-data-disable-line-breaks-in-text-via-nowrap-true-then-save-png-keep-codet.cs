// Title: Generate Code128 Barcode and Save as PNG
// Description: Creates a Code128 barcode from input data, displays the human‑readable text below the bars without line breaks, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes for labeling, inventory, and receipt printing scenarios. Developers often need to customize text placement, wrap behavior, and output formats when integrating barcode creation into .NET applications.
// Prompt: Generate a Code128 barcode from supplied payload data, disable line breaks in text via NoWrap true, then save PNG. Keep CodeText visible below the bars.
// Tags: code128, barcode, generation, png, aspose.barcode, codetext, nowrap, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode, configuring text display, and saving to PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode from the first command‑line argument or a default value,
    /// configures human‑readable text placement and wrapping, saves the image, and writes the output path.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument is used as the barcode payload.</param>
    static void Main(string[] args)
    {
        // Use the first argument as payload if provided; otherwise fall back to a default value.
        string payload = args.Length > 0 ? args[0] : "1234567890";

        // Define the output file name and format.
        string outputPath = "code128.png";

        // Create a BarcodeGenerator for Code128 with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Show human‑readable text below the bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Disable line breaks in the displayed text.
            generator.Parameters.Barcode.CodeTextParameters.NoWrap = true;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
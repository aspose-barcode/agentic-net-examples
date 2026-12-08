// Title: Generate DotCode barcode and save as PNG
// Description: This example creates a DotCode 2‑D barcode from a supplied payload, sets a custom display text below the barcode, and writes the image to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation of 2‑D symbologies. The example uses BarcodeGenerator, EncodeTypes, and CodeTextParameters to customize the visual representation of the barcode. Typical scenarios include creating printable barcodes for inventory, packaging, or mobile scanning applications where developers need to control the displayed text and its location.
// Prompt: Generate a DotCode barcode from valid supplied payload data, set CodeTextParameters.TwoDDisplayText to "DotSample", then save PNG. Use CodeLocation.Below for the displayed replacement text.
// Tags: dotcode, barcode, generation, png, aspose.barcode, codetextparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DotCode barcode, customizing its displayed text, and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies text parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "Aspose";

        // Build the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeSample.png");

        // Initialize the barcode generator for DotCode symbology with the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, payload))
        {
            // Set the text that will be displayed below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "DotSample";

            // Position the displayed text below the barcode graphic.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}
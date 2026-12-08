// Title: Generate Postnet Barcode and Save as PNG
// Description: Demonstrates creating a Postnet barcode, configuring its dimensions, and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Postnet to produce shipping‑label barcodes. Typical use cases include creating postal barcodes for mail automation, where developers need to control size (XDimension) and height (BarHeight) before saving to common image formats like PNG. The snippet showcases key API classes such as BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and the Parameters property for fine‑tuning barcode appearance.
// Prompt: Create a Postnet barcode, set XDimension.Pixels to 2, adjust BarHeight.Pixels to 90, and export PNG.
// Tags: postnet, barcode, generation, png, xdimension, barheight, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Postnet barcode, customizes its dimensions,
/// and saves the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "PostnetBarcode.png");

        // The data to encode in the Postnet barcode (e.g., a ZIP code).
        string codeText = "123456";

        // Create a BarcodeGenerator for the Postnet symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, codeText))
        {
            // Set the X dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set the bar height to 90 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 90f;

            // Save the generated barcode as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Postnet barcode saved to: {outputPath}");
    }
}
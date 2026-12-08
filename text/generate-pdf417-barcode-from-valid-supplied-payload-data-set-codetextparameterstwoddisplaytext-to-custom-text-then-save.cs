// Title: Generate PDF417 barcode with custom display text
// Description: Demonstrates creating a PDF417 barcode, setting a custom two‑dimensional display text, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.Pdf417, configure CodeTextParameters (TwoDDisplayText and Location), and export the barcode image. Typical use cases include embedding machine‑readable data with human‑readable captions in documents or applications. Developers often need to customize display text placement and format when working with 2‑D barcodes.
// Prompt: Generate a Pdf417 barcode from valid supplied payload data, set CodeTextParameters.TwoDDisplayText to "Custom Text", then save PNG. Use CodeLocation.Below for the displayed replacement text.
// Tags: pdf417, barcode, generation, png, aspose.barcode, codetextparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode with custom display text and saves it as a PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode, customizes its display text, and writes the image to disk.
    /// </summary>
    static void Main(string[] args)
    {
        // Payload data to encode in the barcode
        string payload = "SamplePayload123";

        // Build the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417Barcode.png");

        // Create a BarcodeGenerator for PDF417 using the payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, payload))
        {
            // Set the custom text that will be shown below the barcode
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Custom Text";

            // Position the custom text below the barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
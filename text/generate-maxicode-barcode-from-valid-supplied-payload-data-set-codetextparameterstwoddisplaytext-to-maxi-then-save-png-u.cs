// Title: Generate MaxiCode barcode with custom display text and save as PNG
// Description: Creates a MaxiCode barcode using a sample payload, sets the human‑readable text to "Maxi" displayed below the symbol, and saves the image as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode's 2D barcode generation capabilities, focusing on MaxiCode symbology. It shows how to configure the BarcodeGenerator, adjust MaxiCode mode, set X‑dimension, and customize CodeTextParameters for readable text placement. Developers working with shipping, logistics, or inventory systems often need to produce MaxiCode images programmatically for label printing and tracking.
// Prompt: Generate a MaxiCode barcode from valid supplied payload data, set CodeTextParameters.TwoDDisplayText to "Maxi", then save PNG. Use CodeLocation.Below for the displayed replacement text.
// Tags: maxicode, barcode generation, 2d barcode, png, aspose.barcode, codetextparameters, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with custom display text and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures display options, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "maxicode.png");

        // Sample payload for MaxiCode (arbitrary text, using Mode4).
        string payload = "Sample MaxiCode";

        // Create a BarcodeGenerator for MaxiCode with the provided payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, payload))
        {
            // Set MaxiCode mode to 4 (suitable for arbitrary text).
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;

            // Optional: adjust the size of each module (pixel) in the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 15f;

            // Configure human‑readable text: place it below the barcode and set the displayed text.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Maxi";

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}
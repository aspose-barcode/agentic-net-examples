// Title: Encode GS1 Composite Barcode with AI 17 (Expiration Date) using Mode 10
// Description: Demonstrates how to generate a GS1 Composite barcode that includes an expiration date (AI 17) encoded in Mode 10, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite barcode creation. It showcases key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which developers use to produce barcodes for product labeling, inventory, and compliance with GS1 standards.
// Prompt: Encode expiration date AI 17 using Mode 10 with CodeText "(01)12345678901231|(17)991231" and save PNG.
// Tags: gs1 composite, ai17, expiration date, mode10, png, aspose.barcode, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a GS1 Composite barcode that includes an expiration date (AI 17) encoded in Mode 10
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures the barcode generator, sets required parameters,
    /// saves the barcode image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "GS1CompositeMode_10_AI17.png";

        // Create a BarcodeGenerator for a GS1 Composite barcode with the specified CodeText.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(17)991231"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component (Composite Component) to use CC-A (Mode 10) encoding.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to GS1‑Code128, which carries the primary data.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
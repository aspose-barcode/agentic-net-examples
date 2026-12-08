// Title: Encode GS1 Composite barcode with AI 11 using Mode 10 and save as PNG
// Description: Demonstrates how to generate a GS1 Composite barcode that encodes a product identifier and a production date (AI 11) using Mode 10, then saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbology. It shows how to configure the linear and 2‑D components, set X‑dimension, and control code‑text placement using the BarcodeGenerator and related parameter classes. Developers creating product labeling, inventory tracking, or compliance solutions often need to embed multiple Application Identifiers in a single barcode, and this snippet illustrates the typical API usage for such scenarios.
// Prompt: Encode production date AI 11 using Mode 10 with CodeText "(01)12345678901231|(11)991231" and save PNG.
// Tags: gs1 composite barcode, ai11, mode10, png, aspose.barcode, generation, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode that includes a product identifier (AI 01) and a production date (AI 11),
/// configures the barcode parameters for Mode 10, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies required settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode_10_AI11.png");

        // Initialize the barcode generator with GS1 Composite symbology and the required CodeText.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(11)991231"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to use the CC‑A (Composite Component A) type.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to GS1‑Code128, which is required for Mode 10 composites.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
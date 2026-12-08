// Title: Encode GS1 Composite barcode with AI 10 using Mode 10
// Description: Demonstrates generating a GS1 Composite barcode (Mode 10) that encodes a batch number (AI 10) along with a GTIN, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite symbology. It shows how to configure the linear and 2‑D components, set X‑dimension, and hide the human‑readable text using the BarcodeGenerator class. Developers creating product labeling, inventory tracking, or logistics solutions often need to produce GS1 Composite barcodes with specific Application Identifiers and output formats.
// Prompt: Encode batch number AI 10 using Mode 10 with CodeText "(01)12345678901231|(10)0123" and save PNG.
// Tags: gs1 composite barcode, mode10, ai10, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a GS1 Composite barcode (Mode 10) with AI 10 and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode_10_AI10.png");

        // Create a BarcodeGenerator for GS1 Composite symbology with the specified CodeText.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(10)0123"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text (CodeText) from the barcode image.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to be a Composite Component (CC_A).
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use GS1‑Code128 encoding.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
// Title: Encode GS1 Composite barcode with AI 17 expiration date using Mode 10
// Description: Demonstrates how to generate a GS1 Composite barcode that includes an expiration date (AI 17) encoded in Mode 10, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite symbology. It shows how to configure barcode parameters such as X‑dimension, component types, and code‑text location using the BarcodeGenerator class. Developers creating product labeling, logistics, or inventory systems often need to embed GS1 data like GTIN and expiration dates in composite barcodes.
// Prompt: Encode AI 17 expiration date using Mode 10 with CodeText "(01)12345678901231|(17)240101" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, expiration date, mode10, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode containing a GTIN and an AI‑17 expiration date,
/// then saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite_AI17_Mode10.png");

        // Initialize the generator with GS1 Composite symbology and the required code text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(17)240101"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component (Composite Component) to use CC‑A (PDF417)
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to GS1‑Code128, which carries the AI data
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
// Title: Encode GS1 Composite barcode with AI 10 batch number using Mode 10
// Description: Demonstrates encoding a GS1 Composite barcode that includes a primary Application Identifier (01) and a batch number AI (10) using Mode 10, then saving the barcode as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbology and AI encoding. It showcases the use of BarcodeGenerator, EncodeTypes, and related parameter classes to configure linear and 2‑D components, a common requirement for supply‑chain labeling and product tracking solutions. Developers often refer to such samples when implementing GS1 standards in .NET applications.
// Prompt: Encode AI 10 batch number using Mode 10 with CodeText "(01)12345678901231|(10)9999" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai10, mode10, png, aspose.barcode, barcode generation, encode types, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode that includes AI (01) and AI (10) using Mode 10,
/// then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode_10_AI10.png");

        // Set the code text containing the GTIN (AI 01) and batch number (AI 10).
        string codeText = "(01)12345678901231|(10)9999";

        // Create a BarcodeGenerator for GS1 Composite symbology with the specified code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Adjust the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text on the barcode image.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component of the composite barcode to use CC‑A (Composite Component A).
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to GS1‑Code128, which is required for GS1 Composite barcodes.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG file at the specified location.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
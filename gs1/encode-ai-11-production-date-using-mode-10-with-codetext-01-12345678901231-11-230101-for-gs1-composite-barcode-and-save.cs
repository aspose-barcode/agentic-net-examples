// Title: Encode GS1 Composite barcode with AI 11 production date using Mode 10
// Description: This example creates a GS1 Composite barcode that includes a GTIN and an AI‑11 production date, applying Mode 10 settings, and saves the result as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation of GS1 Composite barcodes, covering key classes such as BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters. Typical use cases include packaging and logistics where combined linear and 2‑D components encode product identifiers and additional data. Developers often need to configure component types, X‑dimension, and code‑text placement for compliant GS1 barcodes.
// Prompt: Encode AI 11 production date using Mode 10 with CodeText "(01)12345678901231|(11)230101" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai11, mode10, barcode generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates encoding a GS1 Composite barcode with AI‑11 production date using Mode 10 and saving it as a PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_AI11.png");

        // Create a barcode generator for GS1 Composite with the required code text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(11)230101"))
        {
            // Set visual appearance: X‑dimension and hide linear code text
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure GS1 Composite specific settings for Mode 10
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
// Title: Encode lowercase letters in GS1 Composite barcode with 2D component mode 0
// Description: This example creates a GS1 Composite barcode where the 2D component encodes lowercase alphabetic characters using Mode 0, then saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode composite barcode generation, focusing on GS1CompositeBar settings such as TwoDComponentType, LinearComponentType, and AllowOnlyGS1Encoding. Typical use cases include combining linear and 2‑D symbologies for GS1 applications, customizing component encoding, and exporting to common image formats. Developers working with GS1 Composite symbologies often need to control component modes and encoding rules, which this example illustrates.
// Prompt: Encode lowercase letters in 2D component using Mode 0 with CodeText "(01)12345678901231|abcdefghijklmnopqrstuvwxyz" and save PNG. Disable GS1CompositeBar.AllowOnlyGS1Encoding for the non-GS1 2D data.
// Tags: gs1composite, lowercase, png, barcode, aspose.barcode, encoding, 2dcomponent, mode0

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode with a lowercase 2D component and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_Lowercase.png");

        // Initialize barcode generator with GS1 Composite type and combined code text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|abcdefghijklmnopqrstuvwxyz"))
        {
            // Set module size (pixel dimension) for the barcode
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide human‑readable text (code text) on the image
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure 2D component to use Mode 0 (CC-B)
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Set linear component to GS1‑Code128 symbology
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 data (lowercase letters) in the 2D component
            gen.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as PNG
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
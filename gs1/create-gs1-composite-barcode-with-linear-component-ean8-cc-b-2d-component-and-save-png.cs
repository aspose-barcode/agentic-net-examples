// Title: Generate GS1 Composite barcode with EAN8 linear component and CC_B 2D component
// Description: Demonstrates how to create a GS1 Composite barcode that combines an EAN‑8 linear symbology with a CC_B 2‑dimensional component, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with GS1CompositeBar encoding. It covers configuring X‑dimension, hiding linear text, selecting linear and 2D component types, and exporting to common image formats. Developers working with product labeling, inventory tracking, or retail barcodes often need to generate composite barcodes that embed additional data in a 2D component.
// Prompt: Create GS1 Composite barcode with linear component EAN8, CC_B 2D component, and save PNG.
// Tags: gs1 composite barcode, ean8, cc_b, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creation of a GS1 Composite barcode (EAN‑8 + CC_B) and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output file path to console.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_EAN8_CC_B.png");
        // Code text includes linear part and composite data in GS1 format
        string codeText = "12345670|(10)ABCD0123(240)0123456789";

        // Initialize generator with GS1 Composite encoding and the provided code text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set X-dimension to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Hide linear component's human‑readable text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            // Specify 2D component type as CC_B
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;
            // Set linear component type to EAN‑8
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN8;

            // Save the generated barcode as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform user of saved file location
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
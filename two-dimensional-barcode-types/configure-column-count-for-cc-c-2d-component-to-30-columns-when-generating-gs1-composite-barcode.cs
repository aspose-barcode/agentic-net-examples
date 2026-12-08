// Title: Configure PDF417 column count for GS1 Composite barcode (CC_C) to 30 columns
// Description: Demonstrates how to generate a GS1 Composite barcode with the CC_C (PDF417) component configured to use 30 columns. Shows setting component types, allowing non‑GS1 data, and saving as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite barcode creation. It illustrates using BarcodeGenerator, EncodeTypes, TwoDComponentType, and PDF417 parameters to customize composite barcodes. Developers often need to adjust 2D component settings such as column count, encoding mode, and visual appearance when integrating barcodes into packaging or labeling solutions.
// Prompt: Configure column count for CC_C 2D component to 30 columns when generating a GS1 Composite barcode.
// Tags: gs1 composite, pdf417, column count, barcode generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates configuring a GS1 Composite barcode with a CC_C (PDF417) component set to 30 columns.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "GS1Composite_CC_C_30Columns.png");
        // Composite barcode data: (01) GTIN followed by linear data separated by '|'
        string codeText = "(01)01234567890128|HelloWorld";

        // Initialize the generator for a GS1 Composite barcode with the provided data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the 2D component to CC_C (PDF417) and the linear component to GS1 Code128
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 data in the 2D component (optional, set to false to enforce GS1 only)
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Configure the PDF417 component to use 30 columns
            generator.Parameters.Barcode.Pdf417.Columns = 30;

            // Optional visual tweaks: set module size and hide human‑readable text
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
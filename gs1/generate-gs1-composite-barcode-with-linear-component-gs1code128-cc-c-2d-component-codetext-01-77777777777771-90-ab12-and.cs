// Title: Generate GS1 Composite barcode with GS1Code128 linear component and CC_C 2D component
// Description: Demonstrates how to create a GS1 Composite barcode using Aspose.BarCode, configuring the linear component as GS1Code128 and the 2‑D component as CC_C, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on composite symbologies. It shows how to use the BarcodeGenerator class together with EncodeTypes.GS1CompositeBar and the GS1CompositeBar parameters to set linear and 2‑D component types, adjust X‑dimension, and control code‑text placement. Developers creating GS1‑compliant barcodes for retail, logistics, or healthcare can use this pattern to produce images in various formats.
// Prompt: Generate a GS1 Composite barcode with linear component GS1Code128, CC_C 2D component, CodeText "(01)77777777777771|(90)AB12" and save PNG.
// Tags: gs1 composite barcode, gs1code128, cc_c, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a GS1 Composite barcode and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode with specified parameters and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite.png");

        // Define the GS1 Composite code text containing Application Identifiers
        string codeText = "(01)77777777777771|(90)AB12";

        // Initialize the barcode generator for a GS1 Composite symbology with the provided code text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable code text (not needed for composite barcodes)
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component type to CC_C (Composite Component C)
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

            // Set the linear component type to GS1Code128
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 encoding if required (kept false for strict GS1 compliance)
            gen.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image to the specified path
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
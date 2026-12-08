// Title: Generate GS1 Composite barcode with CC_B 2D component and GS1Code128 linear component
// Description: Demonstrates how to create a GS1 Composite barcode that combines a GS1Code128 linear component with a CC_B 2D component, and saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class to produce composite barcodes. It shows configuring X‑dimension, hiding the human‑readable text, selecting the two‑dimensional component type (CC_B) and the linear component type (GS1Code128). Developers creating packaging, shipping labels, or retail barcodes often need to generate GS1 Composite symbols for compliance and scanning efficiency.
// Prompt: Produce a GS1 Composite barcode with GS1Code128 linear component, CC_B 2D component, and save PNG.
// Tags: gs1 composite barcode, gs1code128, cc_b, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a GS1 Composite barcode (GS1Code128 + CC_B) and saves it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, configures barcode generator, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "GS1Composite_CC_B.png");

        // Define the GS1 composite code text (linear + 2D components)
        string codeText = "(01)98898765432106(3202)012345|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator with the composite type and code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X-dimension (pixel size) for the barcode modules
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text (code text) from the image
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component type to CC_B
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Set the linear component type to GS1Code128
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
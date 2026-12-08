// Title: Create GS1 Composite barcode with UPCA linear component and CC_B 2D component
// Description: Demonstrates generating a GS1 Composite barcode that combines a UPC-A linear symbology with a CC‑B 2‑D component, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure composite barcodes using the BarcodeGenerator class. It shows setting X‑dimension, hiding the human‑readable text, selecting the linear component type (UPCA) and the 2‑D component type (CC_B), and exporting the result. Developers working with product labeling, inventory, or retail systems often need to create GS1 Composite symbols for combined linear and matrix data.
// Prompt: Create a GS1 Composite barcode with linear component UPCA, CC_B 2D component, CodeText "001234567895|(10)9999" and save PNG.
// Tags: gs1 composite barcode, upca, cc_b, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a GS1 Composite barcode with a UPC‑A linear component and a CC‑B 2‑D component, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the resulting PNG image
        string outputPath = Path.Combine(outputDir, "GS1Composite_UPCA_CC_B.png");

        // Initialize the barcode generator with the GS1 Composite type and the required code text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "001234567895|(10)9999"))
        {
            // Set the X dimension (pixel size) of the barcode modules
            gen.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text (code text) from the linear component
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the composite components: 2‑D component type CC_B and linear component type UPCA
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.UPCA;

            // Save the generated barcode as a PNG image to the specified path
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
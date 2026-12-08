// Title: Generate GS1 Composite barcode with UPCA linear and CC_B 2D components
// Description: Demonstrates creating a GS1 Composite barcode that combines a linear UPC-A component with a CC_B 2D component, then saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure composite symbologies using the BarcodeGenerator class. Developers often need to produce GS1 Composite barcodes for retail and logistics, combining linear and 2‑D data. The code shows setting X‑dimension, hiding human‑readable text, selecting component types, and exporting the image.
// Prompt: Create GS1 Composite barcode with linear component UPCA, CC_B 2D component, and save PNG.
// Tags: gs1 composite barcode, upca, cc_b, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating and saving a GS1 Composite barcode with a UPC-A linear component and a CC_B 2D component.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_UPCA_CC_B.png");
        // GS1 Composite code text with application identifiers
        string codeText = "001234567895|(10)ABCD0123(240)0123456789";

        // Initialize generator with GS1 Composite symbology and the code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Hide human‑readable text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            // Specify the 2D component type as CC_B
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;
            // Specify the linear component type as UPC-A
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.UPCA;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
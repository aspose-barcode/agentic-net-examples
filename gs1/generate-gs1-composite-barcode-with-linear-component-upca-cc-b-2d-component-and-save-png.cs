// Title: Generate GS1 Composite barcode with UPCA linear component and CC_B 2D component
// Description: Demonstrates creating a GS1 Composite barcode where the linear part is UPCA and the 2‑D component is CC_B, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure composite symbologies using the BarcodeGenerator class. It shows setting X‑dimension, hiding human‑readable text, selecting linear and 2‑D component types, and exporting the result. Developers working with GS1 Composite barcodes for retail or logistics can use this pattern to produce combined linear/2‑D barcodes in various image formats.
// Prompt: Generate a GS1 Composite barcode with linear component UPCA, CC_B 2D component, and save PNG.
// Tags: gs1 composite, upca, cc_b, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a GS1 Composite barcode (UPCA + CC_B) and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output file path to console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputFile = Path.Combine(Environment.CurrentDirectory, "GS1Composite_UPCA_CC_B.png");

        // GS1 composite code text with application identifiers (e.g., (10) for batch, (240) for additional data)
        string codeText = "001234567895|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator for GS1 Composite symbology with the specified code text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the module (X) dimension in pixels to control barcode size
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text (code text) from the image
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the linear component type as UPCA
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.UPCA;

            // Specify the 2‑D component type as CC_B
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}
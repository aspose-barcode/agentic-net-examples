// Title: Generate GS1 Composite barcode with EAN8 linear and CC_A 2D components
// Description: Demonstrates creating a GS1 Composite barcode where the linear component is EAN‑8 and the 2‑D component is CC_A, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure GS1 Composite barcodes using the BarcodeGenerator class. It shows setting X‑dimension, hiding the human‑readable text, selecting linear and 2‑D component types, and exporting the result. Developers working with product labeling, inventory, or retail scanning often need to produce composite barcodes that combine linear and matrix symbologies for enhanced data capacity.
// Prompt: Generate a GS1 Composite barcode with linear component EAN8, CC_A 2D component, CodeText "20123451|(10)001" and save PNG.
// Tags: gs1 composite barcode, ean8, cc_a, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating GS1 Composite barcode generation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_EAN8_CC_A.png");
        // Barcode data: GS1 Application Identifier (01) followed by product code and a (10) AI for batch/lot
        string codeText = "20123451|(10)001";

        // Initialize generator with GS1 Composite symbology and the code text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the module (X) size to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Hide human‑readable text (not needed for composite barcodes)
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            // Specify linear component type as EAN‑8
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN8;
            // Specify 2‑D component type as CC_A
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
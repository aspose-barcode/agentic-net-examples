// Title: Generate GS1 Composite barcode with GS1Code128 linear component and CC_C 2D component
// Description: Demonstrates creating a GS1 Composite barcode where the linear component is GS1Code128 and the 2‑D component is CC_C, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure GS1 Composite symbology using the BarcodeGenerator class. It shows setting module size, hiding human‑readable text, selecting linear and 2‑D component types, and exporting the result to PNG. Developers working with GS1 standards, composite barcodes, or needing custom barcode images can use this pattern as a reference.
// Prompt: Generate a GS1 Composite barcode with linear component GS1Code128, CC_C 2D component, and save PNG.
// Tags: gs1 composite, barcode generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a GS1 Composite barcode with GS1Code128 linear component and CC_C 2D component, saved as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite_CC_C.png");

        // Sample GS1 Composite code text: linear part | 2D part
        string codeText = "(01)98898765432106(3202)012345|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator with GS1 Composite symbology and the sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the module (X) dimension to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text beneath the barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the GS1 Composite components:
            // - Linear component uses GS1Code128 symbology
            // - 2‑D component uses CC_C type
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
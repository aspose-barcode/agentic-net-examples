// Title: Generate GS1 Composite barcode with UPCA linear and CC_B 2D components
// Description: This example creates a GS1 Composite barcode using a UPCA linear component and a CC_B 2‑D component, then saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode composite barcode generation, covering the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat output options. Typical scenarios include retail and logistics where GS1 Composite symbols combine linear and 2‑D data for enhanced scanning. Developers often need to configure component types, dimensions, and code‑text visibility when creating such barcodes.
// Prompt: Generate a GS1 Composite barcode with linear component UPCA, CC_B 2D component, CodeText "001234567895|(11)230101" and save PNG.
// Tags: gs1 composite, upca, cc_b, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode with a UPCA linear component
/// and a CC_B 2‑D component, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_UPCA_CC_B.png");

        // Initialize the barcode generator with GS1 Composite type and the required code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "001234567895|(11)230101"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text because the composite barcode encodes it internally.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the linear component as UPCA.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.UPCA;

            // Specify the 2‑D component as CC_B.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
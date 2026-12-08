// Title: Generate a GS1 Composite barcode with GS1Code128 linear and CC_C 2D components
// Description: This example creates a GS1 Composite barcode that combines a GS1Code128 linear component with a CC_C 2D component, then saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode composite barcode generation, a common task for retail and logistics applications that require both linear and 2‑D data. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure barcode parameters such as X‑dimension, component types, and human‑readable text visibility. Developers often need to produce GS1 Composite barcodes for product identification, inventory tracking, and point‑of‑sale systems.
// Prompt: Create a GS1 Composite barcode with GS1Code128 linear component, CC_C 2D component, and save PNG.
// Tags: gs1 composite, gs1code128, cc_c, barcode generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating and saving a GS1 Composite barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the GS1 Composite barcode data (linear + 2D components)
        string codeText = "(01)98898765432106|(10)ABCD0123(240)0123456789";

        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_CC_C.png");

        // Initialize the barcode generator with the composite type and data
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text (code text) on the image
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the 2D component type as CC_C
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

            // Specify the linear component type as GS1Code128
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
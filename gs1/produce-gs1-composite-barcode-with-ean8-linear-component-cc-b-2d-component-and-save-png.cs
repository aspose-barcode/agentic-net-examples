// Title: Generate GS1 Composite barcode with EAN8 linear and CC_B 2D components
// Description: Demonstrates how to create a GS1 Composite barcode that combines an EAN‑8 linear component with a CC_B 2‑dimensional component, then saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1CompositeBar. It shows configuring X‑dimension, hiding linear text, selecting linear and 2‑D component types, and exporting the result. Developers working with composite barcodes for retail or logistics often need to combine linear and QR‑like components, and this snippet provides a quick reference for those common tasks.
// Prompt: Produce a GS1 Composite barcode with EAN8 linear component, CC_B 2D component, and save PNG.
// Tags: gs1 composite barcode, ean8, cc_b, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a GS1 Composite barcode (EAN‑8 + CC_B) and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output file path to console.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_EAN8_CC_B.png");

        // GS1 code text with Application Identifiers for the composite barcode.
        string codeText = "20123451|(10)ABCD0123(240)0123456789";

        try
        {
            // Create a BarcodeGenerator for a GS1 Composite barcode using the specified code text.
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
            {
                // Set the module (X‑dimension) size in pixels.
                gen.Parameters.Barcode.XDimension.Pixels = 2f;

                // Hide the linear component's human‑readable text.
                gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Specify the linear component type as EAN‑8.
                gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN8;

                // Specify the 2‑D component type as CC_B.
                gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

                // Save the generated barcode as a PNG image.
                gen.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
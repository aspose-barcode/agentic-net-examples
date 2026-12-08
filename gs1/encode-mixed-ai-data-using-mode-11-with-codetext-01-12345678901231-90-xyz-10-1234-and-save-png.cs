// Title: Encode mixed AI data using GS1 Composite Mode 11 and save as PNG
// Description: Demonstrates how to generate a GS1 Composite barcode (Mode 11) with mixed Application Identifier data and export it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbologies. It shows how to configure the linear and 2‑D components, set X‑dimension, and control code‑text placement using the BarcodeGenerator and related parameter classes. Developers creating product identification, inventory, or logistics labels often need to encode multiple AI fields in a single composite barcode.
// Prompt: Encode mixed AI data using Mode 11 with CodeText "(01)12345678901231|(90)XYZ(10)1234" and save PNG.
// Tags: gs1 composite barcode, mode 11, png output, aspnet.barcode, barcode generation, encode types, code text parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding mixed AI data in a GS1 Composite Mode 11 barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode_11.png");

        // Create a BarcodeGenerator for GS1 Composite (Mode 11) with the specified mixed AI code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(90)XYZ(10)1234"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable code text from the generated image.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component of the composite barcode to use CC‑A (Composite Component A).
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component of the composite barcode to GS1 Code 128.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
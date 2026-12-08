// Title: Encode numeric data only using Mode 0 for GS1 Composite barcode and save as PNG
// Description: Demonstrates how to generate a GS1 Composite barcode with numeric data encoded in Mode 0, disabling GS1‑only restriction for the 2‑D component, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with GS1CompositeBar settings. It shows configuring linear and 2‑D components, adjusting X‑dimension, hiding human‑readable text, and controlling GS1 encoding rules. Developers creating GS1 Composite symbols for packaging or inventory systems can reference this pattern.
// Prompt: Encode numeric data only using Mode 0 with CodeText "(01)12345678901231|9876543210" for GS1 Composite barcode and save PNG. Disable GS1CompositeBar.AllowOnlyGS1Encoding for the non-GS1 2D data.
// Tags: gs1 composite, barcode generation, png output, encode types, aspose barcode, mode0, numeric encoding

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode with numeric data encoded in Mode 0 and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters, generates the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Output file name
        string outputPath = "GS1CompositeMode0.png";

        // Initialize the generator with the desired symbology and code text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|9876543210"))
        {
            // Set the module (X) size to 2 pixels for better resolution
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text beneath the barcode
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the linear component to use GS1‑Code128
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Configure the 2‑D component to use CC‑B (Composite Component B)
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Allow non‑GS1 data in the 2‑D component (Mode 0)
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
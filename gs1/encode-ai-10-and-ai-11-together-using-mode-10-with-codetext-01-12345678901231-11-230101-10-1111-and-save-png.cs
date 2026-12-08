// Title: Encode GS1 Composite barcode with AI 10 and AI 11 using Mode 10
// Description: Demonstrates how to generate a GS1 Composite barcode that combines AI 10 (batch/lot) and AI 11 (production date) in Mode 10, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbologies. It shows how to configure the linear and 2‑D components, set X‑dimension, and control code‑text placement using the BarcodeGenerator class. Developers creating GS1‑compliant labels, such as for product tracking or logistics, can use this pattern to embed multiple Application Identifiers in a single barcode.
// Prompt: Encode AI 10 and AI 11 together using Mode 10 with CodeText "(01)12345678901231|(11)230101(10)1111" and save PNG.
// Tags: gs1composite, barcode, generation, png, aspose.barcode, ai10, ai11, mode10

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode containing AI 10 and AI 11,
/// configures its visual parameters, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "GS1CompositeMode_10_AI11_AI10.png");

        // Initialize the barcode generator with GS1 Composite symbology and the required code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(11)230101(10)1111"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to be a CC‑A (Composite Component A) type.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use GS1‑Code128 encoding.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode image as a PNG file.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
// Title: Encode AI 90 alphanumeric data with GS1 Composite Mode 11
// Description: Demonstrates encoding AI (90) alphanumeric data using GS1 Composite Mode 11 and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite barcode creation. It shows how to configure the linear and 2‑D components, set X‑dimension, and hide the human‑readable text using the BarcodeGenerator, EncodeTypes, and related parameter classes. Developers creating GS1‑128 or GS1‑Composite barcodes for product identification, logistics, or inventory can use this pattern to produce high‑resolution PNG files.
// Prompt: Encode AI 90 alphanumeric data using Mode 11 with CodeText "(01)12345678901231|(90)9K12(10)0123" and save PNG.
// Tags: gs1, composite, barcode, mode11, alphanumeric, png, aspnet.barcode, barcodegenerator, encodetypes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding AI 90 alphanumeric data using GS1 Composite Mode 11 and saving as PNG.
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

        // Create a BarcodeGenerator for GS1 Composite symbology with the required CodeText.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(90)9K12(10)0123"))
        {
            // Set the X-dimension (module width) to 2 pixels for higher resolution.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text (CodeText) from the generated image.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component type to CC_A (Composite Component A).
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to GS1‑Code128.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
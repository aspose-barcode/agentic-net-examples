// Title: Encode GS1 Composite Mode 11 barcode with alphanumeric data and save PNG
// Description: Demonstrates how to generate a GS1 Composite barcode (Mode 11) containing alphanumeric data and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create GS1 Composite barcodes. Developers often need to encode product identifiers and additional data in a single barcode for retail and logistics applications, requiring configuration of both linear and 2‑D components.
// Prompt: Encode alphanumeric data using Mode 11 with CodeText "(01)12345678901231|(90)ABCD1234" and save PNG.
// Tags: gs1 composite barcode, mode 11, encode, png, aspose.barcode, barcodegenerator, encodetypes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite Mode 11 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "GS1CompositeMode_11.png");

        // Initialize the barcode generator with the GS1 Composite type and the required CodeText.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(90)ABCD1234"))
        {
            // Set the X-dimension (module width) in pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text on the barcode.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component (Composite Component) to be CC-A.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use GS1‑Code128 encoding.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
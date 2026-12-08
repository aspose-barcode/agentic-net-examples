// Title: Generate GS1 Composite Barcode with PNG Output
// Description: Demonstrates creating a GS1 Composite barcode (linear GS1 Code128 + 2‑D component) and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure GS1 Composite barcodes using the BarcodeGenerator class. It shows setting the linear component type, allowing non‑GS1 data in the 2‑D component, selecting a 2‑D component variant, and disabling human‑readable text. Developers working with GS1 standards, composite symbologies, or custom barcode rendering will find this pattern useful.
// Prompt: Generate a GS1 composite PNG from "(01)12345678901231|NONGS1DATA" with AllowOnlyGS1Encoding=false and a GS1Code128 linear component.
// Tags: gs1 composite, barcode generation, png, aspose.barcode, encodetypes, gscode128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a GS1 Composite barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite.png");

        // The raw data to encode: GS1 Application Identifier (01) followed by a 14‑digit GTIN and a non‑GS1 payload.
        string codeText = "(01)12345678901231|NONGS1DATA";

        // Initialize the barcode generator with the GS1 Composite symbology and the data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Configure the linear component to use GS1 Code128.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 data in the 2‑D component (required for the "NONGS1DATA" part).
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Choose the 2‑D component type; CC_A is one of the supported variants.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Hide the human‑readable text beneath the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
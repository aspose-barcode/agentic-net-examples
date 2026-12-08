// Title: Encode GS1 Composite barcode with AI 10 batch number using Mode 10
// Description: Demonstrates how to generate a GS1 Composite barcode that includes an AI‑10 batch number using Mode 10 encoding and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite barcode creation. It shows how to configure the linear and 2‑D components, set GS1‑specific options, and control barcode appearance using the BarcodeGenerator class. Developers working with product identification, logistics, or inventory systems often need to produce GS1 Composite symbols for scanning applications.
// Prompt: Encode AI 10 batch number using Mode 10 with CodeText "(01)12345678901231|(10)5555" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai10, mode10, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode that contains an AI‑10 batch number using Mode 10 encoding
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures GS1 settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode_10_AI10.png");

        // The GS1 Application Identifier (AI) string: GTIN (01) and batch number (10).
        string codeText = "(01)12345678901231|(10)5555";

        // Initialize the barcode generator for a GS1 Composite symbol with the specified code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component (Composite Component) to use CC‑A (PDF417) format.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to GS1‑Code128, which is required for GS1 Composite barcodes.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Enforce GS1‑specific encoding rules (e.g., proper AI handling).
            gen.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = true;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
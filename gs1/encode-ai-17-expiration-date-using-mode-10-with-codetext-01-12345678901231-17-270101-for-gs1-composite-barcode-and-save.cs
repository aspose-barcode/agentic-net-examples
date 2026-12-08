// Title: Encode GS1 Composite barcode with AI 17 expiration date using Mode 10
// Description: This example shows how to generate a GS1 Composite barcode that contains an expiration date (AI 17) encoded in Mode 10, and then save the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation of GS1 Composite symbols, covering configuration of linear and 2‑D components, X‑dimension, and code‑text placement. Typical for product labeling, inventory, and logistics where GS1 standards are required. Developers often use BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters to create compliant barcodes.
// Prompt: Encode AI 17 expiration date using Mode 10 with CodeText "(01)12345678901231|(17)270101" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai17, mode10, png, barcode generation, aspose.barcode, encode, expiration date

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode that includes an AI 17 expiration date encoded in Mode 10
/// and saves the barcode image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters, creates the barcode,
    /// saves it to disk, and writes the output path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputPath = "GS1Composite_AI17_Mode10.png";

        // Create a BarcodeGenerator for a GS1 Composite barcode with the required code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(17)270101"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to be a CC‑A (Composite Component A) symbol.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use GS1‑Code128 encoding.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved barcode image.
        Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputPath)}");
    }
}
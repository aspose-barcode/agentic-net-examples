// Title: Generate GS1 Composite barcode with AI 10 batch number using Mode 10
// Description: This example encodes a GS1 Composite barcode containing the GTIN (AI 01) and a batch number (AI 10) using Mode 10, then saves the image as PNG.
// Category-Description: Demonstrates Aspose.BarCode generation of GS1 Composite barcodes, covering configuration of linear and 2‑D components, X‑dimension, and code‑text placement. Useful for developers creating GS1‑128 or GS1‑Composite symbols for product identification and traceability, illustrating key classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Encode AI 10 batch number using Mode 10 with CodeText "(01)12345678901231|(10)7777" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai10, mode10, barcode generation, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a GS1 Composite barcode with AI 10 batch number using Mode 10 and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode_10_AI10.png");
        try
        {
            // Initialize BarcodeGenerator with GS1 Composite type and the required code text
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(10)7777"))
            {
                // Set X-dimension to 2 pixels for better readability
                gen.Parameters.Barcode.XDimension.Pixels = 2;

                // Hide linear component's human‑readable text
                gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Configure the 2‑D component to use CC‑A (Composite Component A)
                gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

                // Set the linear component to GS1‑Code128
                gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

                // Save the generated barcode as a PNG image
                gen.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved
            Console.WriteLine("Barcode saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
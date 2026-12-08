// Title: Encode GS1 Composite barcode with AI 11 production date using Mode 10
// Description: Demonstrates creating a GS1 Composite barcode that encodes a GTIN and a production date (AI 11) using Mode 10, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode composite barcode generation category, showcasing how to configure GS1 Composite barcodes with both linear (GS1‑Code128) and 2‑D (CC‑A) components. It highlights key API classes such as BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters, which developers commonly use to produce GS1‑compliant barcodes for packaging and logistics applications.
// Prompt: Encode AI 11 production date using Mode 10 with CodeText "(01)12345678901231|(11)250101" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai11, mode10, png, aspose.barcode, barcode generation, code128, cc_a, encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode containing a GTIN and an AI‑11 production date,
/// using Mode 10 for the 2‑D component, and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the PNG file to disk.
    /// </summary>
    static void Main()
    {
        // Define the full output path for the generated PNG image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_AI11_Mode10.png");

        // Initialize the barcode generator with GS1 Composite type and the required CodeText.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(11)250101"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to use CC_A (Mode 10) which supports AI‑11.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A; // Mode 10

            // Set the linear component to GS1‑Code128, the standard for GS1 Composite barcodes.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Optional: allow non‑GS1 data in the 2‑D component (kept false for strict GS1 compliance).
            gen.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
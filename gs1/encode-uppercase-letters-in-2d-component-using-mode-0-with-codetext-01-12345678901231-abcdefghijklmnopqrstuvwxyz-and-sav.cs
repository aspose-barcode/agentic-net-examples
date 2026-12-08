// Title: Encode uppercase letters in GS1 Composite barcode (Mode 0) and save as PNG
// Description: Demonstrates how to generate a GS1 Composite barcode with a linear GS1‑Code128 component and a CC‑B 2‑D component containing uppercase letters, then save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite symbology. It shows usage of BarcodeGenerator, EncodeTypes, TwoDComponentType, and GS1CompositeBar settings to control component types, encoding mode, and GS1 restrictions. Developers often need such samples when creating mixed linear/2‑D barcodes for product identification and packaging.
// Prompt: Encode uppercase letters in 2D component using Mode 0 with CodeText "(01)12345678901231|ABCDEFGHIJKLMNOPQRSTUVWXYZ" and save PNG. Disable GS1CompositeBar.AllowOnlyGS1Encoding for the non-GS1 2D data.
// Tags: gs1 composite, mode0, uppercase, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode (Mode 0) where the 2‑D component contains uppercase letters,
/// then saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters, creates the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode0_Uppercase.png");

        // Initialize the generator with GS1 Composite symbology and the combined linear/2‑D code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|ABCDEFGHIJKLMNOPQRSTUVWXYZ"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to be of type CC‑B (Mode 0) and the linear component to be GS1‑Code128.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 data in the 2‑D component (uppercase letters) by disabling strict GS1 enforcement.
            gen.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode image as a PNG file.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
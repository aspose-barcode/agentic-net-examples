// Title: Encode mixed non‑GS1 data in a GS1 Composite barcode (Mode 0) and save as PNG
// Description: Demonstrates disabling AllowOnlyGS1Encoding to embed both GS1 and non‑GS1 data in a GS1 Composite barcode, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category focusing on GS1 Composite barcodes. It shows how to configure linear and 2‑D components, set encoding modes, and control GS1 compliance using the GS1CompositeBar class. Developers often need to create composite symbols that combine GS1 data with custom text for packaging, logistics, or retail applications.
// Prompt: Encode mixed non-GS1 data using Mode 0 with CodeText "(01)12345678901231|MIXED123" after disabling AllowOnlyGS1Encoding, then save PNG. Disable GS1CompositeBar.AllowOnlyGS1Encoding for the non-GS1 2D data.
// Tags: gs1 composite barcode, mixed data, mode 0, png output, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding mixed GS1 and non‑GS1 data in a GS1 Composite barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode with specific parameters and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMixed.png");

        // Create a barcode generator for GS1 Composite (Mode 0) with the combined code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|MIXED123"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text (code text) on the image.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to be a CC‑B (Composite Component B) symbol.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Set the linear component to use GS1‑Code128 symbology.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow encoding of non‑GS1 data in the 2‑D component.
            gen.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
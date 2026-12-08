// Title: Encode GS1 Composite barcode with Mode 0 digits only and save as PNG
// Description: Demonstrates encoding a GS1 Composite barcode using digits only (Mode 0) with a specific CodeText, disabling GS1-only restriction for the 2D component, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on creating GS1 Composite barcodes. It shows how to configure BarcodeGenerator, set X‑Dimension, hide linear text, select 2D component type, choose linear component type, and control GS1 encoding rules. Developers use these APIs to produce combined linear‑and‑2D barcodes for retail, logistics, and inventory applications.
// Prompt: Encode digits only using Mode 0 with CodeText "(01)12345678901231|012345" for GS1 Composite barcode and save PNG. Disable GS1CompositeBar.AllowOnlyGS1Encoding for the non-GS1 2D data.
// Tags: gs1 composite, barcode generation, png, aspose.barcode, encode types, mode0, digits only

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode with digit‑only encoding (Mode 0) and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode0_Digits.png");

        // Initialize the barcode generator for a GS1 Composite barcode with the specified CodeText.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|012345"))
        {
            // Set the X dimension (module size) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text for the linear component.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component to be of type CC‑B.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Set the linear component to use GS1‑Code128 encoding.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 encoding for the 2D component (required for the provided data).
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
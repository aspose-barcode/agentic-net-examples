// Title: Encode GS1 Composite Mode 11 with AI 90 and AI 10 to PNG
// Description: Demonstrates generating a GS1 Composite barcode (Mode 11) that includes Application Identifier 90 and an additional AI 10, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbologies. It shows how to configure the linear and 2‑D components, set X‑dimension, and control code‑text placement using the BarcodeGenerator and related parameter classes. Developers creating GS1‑compliant barcodes for logistics, retail, or healthcare often need to combine multiple AIs and output the result in common image formats.
// Prompt: Encode AI 90 with additional AI 10 using Mode 11 with CodeText "(01)12345678901231|(90)AB12(10)2222" and save PNG.
// Tags: gs1 composite, mode 11, ai90, ai10, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode (Mode 11) with AI 90 and AI 10 and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode_11_AI90_AI10.png");

        // Initialize the barcode generator with GS1 Composite symbology and the required code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(90)AB12(10)2222"))
        {
            // Set the X-dimension (pixel width of the narrowest bar) to 2 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text for the linear component.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component type to CC‑A (Composite Component A).
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use GS1 Code128 encoding.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
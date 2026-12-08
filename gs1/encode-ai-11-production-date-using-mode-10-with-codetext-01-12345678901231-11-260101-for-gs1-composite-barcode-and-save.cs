// Title: Encode GS1 Composite barcode with AI 11 production date using Mode 10
// Description: Demonstrates how to generate a GS1 Composite barcode that encodes a product identifier and a production date (AI 11) using Mode 10, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbology. It shows how to configure linear and 2‑D components, adjust X‑dimension, and suppress human‑readable text using the BarcodeGenerator class. Developers creating GS1‑compliant labels, such as retail or logistics solutions, can use this pattern to embed multiple Application Identifiers in a single barcode.
// Prompt: Encode AI 11 production date using Mode 10 with CodeText "(01)12345678901231|(11)260101" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode that includes a product identifier (AI 01) and a production date (AI 11) using Mode 10,
/// then saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_AI11_Mode10.png");

        // Initialize the barcode generator with GS1 Composite symbology and the required CodeText.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(11)260101"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text (CodeText) from the linear component.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component of the composite barcode to use CC‑A (Composite Component A).
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to GS1‑Code128 encoding.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
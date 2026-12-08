// Title: Generate GS1 Composite Barcode with EAN13 Linear Component and CC_A 2D Component
// Description: Demonstrates how to create a GS1 Composite barcode that combines an EAN‑13 linear symbology with a CC_A 2‑D component and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class to produce GS1 Composite barcodes. It shows how to configure X‑dimension, hide linear text, select the 2‑D component type (CC_A), and set the linear component (EAN13). Developers creating product identification labels or packaging often need to generate such composite barcodes for retail and logistics applications.
// Prompt: Generate a GS1 composite PNG with EAN13 linear data, a CC_A secondary component and valid component payloads.
// Tags: gs1 composite, ean13, cc_a, png, barcode generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a GS1 Composite barcode (EAN‑13 linear + CC_A 2‑D) and saves it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, saves the image, and writes the output path.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_EAN13.png");

        // Initialize the barcode generator with GS1 Composite type and the required data payload
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "2001234567893|(10)ABCD0123(240)0123456789"))
        {
            // Set the X-dimension (module width) in pixels
            gen.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the linear component's human‑readable text
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the 2‑D component type as CC_A
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use the EAN13 symbology
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN13;

            // Save the generated barcode as a PNG image
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
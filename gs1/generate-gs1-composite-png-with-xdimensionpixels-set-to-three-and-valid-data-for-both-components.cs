// Title: Generate GS1 Composite barcode PNG with custom X-dimension
// Description: Demonstrates creating a GS1 Composite barcode image using Aspose.BarCode, setting the X-dimension in pixels and providing valid data for both linear and 2‑D components.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on composite symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters to configure linear and 2‑D components, a common requirement for retail and logistics applications that need GS1‑128 and QR/GS1‑DataMatrix composites. Developers often refer to such samples when integrating barcode creation into automated document workflows.
/// Prompt: Generate a GS1 composite PNG with XDimension.Pixels set to three and valid data for both components.
/// Tags: gs1, composite, barcode, generation, png, xdimension, pixels, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode PNG with a custom X-dimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, saves as PNG, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite.png");

        // Initialize the barcode generator with the GS1 Composite symbology and valid composite data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)01234567890128|(10)ABCD1234"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Disable the human‑readable text (code text) display.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the linear component type (GS1‑128).
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Specify the 2‑D component type (CC‑A, e.g., QR Code).
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
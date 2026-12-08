// Title: Generate GS1 Composite barcode with custom XDimension and save PNG
// Description: Demonstrates setting the linear component's XDimension to 2 pixels for a GS1 Composite barcode and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension, component types, and code text layout. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common for developers creating composite barcodes for packaging, logistics, and retail applications.
// Prompt: Set XDimension.Pixels to 2 for GS1 Composite barcode linear component and save PNG.
// Tags: gs1 composite barcode, xdimension, png output, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode with a custom XDimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode, configures its parameters, and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "GS1Composite.png");

        // Sample GS1 Composite code text containing linear and 2D components.
        string codeText = "(01)98898765432106(3202)012345|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator for GS1 Composite symbology.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the linear component's XDimension to 2 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text (code text) from the image.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component type (Composite Component A).
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use GS1‑Code128 encoding.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
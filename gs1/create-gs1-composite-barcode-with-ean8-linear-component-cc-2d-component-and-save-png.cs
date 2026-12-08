// Title: Create GS1 Composite barcode with EAN8 linear and CC_A 2D components
// Description: Demonstrates generating a GS1 Composite barcode that combines an EAN‑8 linear component with a CC_A 2‑dimensional component and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure composite symbologies using the BarcodeGenerator class. It shows setting X‑dimension, hiding linear text, selecting the 2D component type (CC_A) and linear component type (EAN8). Developers creating GS1‑compliant barcodes for packaging, retail, or logistics often need to combine linear and 2D data in a single symbol, and this snippet provides a concise reference.
// Prompt: Create a GS1 Composite barcode with EAN8 linear component, CC_A 2D component, and save PNG.
// Tags: gs1 composite, ean8, cc_a, barcode generation, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode that includes an EAN8 linear component and a CC_A 2D component,
/// then saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters, creates the barcode, and writes the output file path.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputFile = Path.Combine(Environment.CurrentDirectory, "GS1Composite_EAN8_CC_A.png");

        // GS1 Composite code text: linear part + 2D part separated by '|'.
        string codeText = "20123451|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator for GS1 Composite symbology with the provided code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            gen.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the linear component's human‑readable text.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the 2D component type as CC_A.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Specify the linear component type as EAN8.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN8;

            // Save the generated barcode as a PNG image.
            gen.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}
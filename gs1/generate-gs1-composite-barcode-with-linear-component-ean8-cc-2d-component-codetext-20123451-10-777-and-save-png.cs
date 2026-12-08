// Title: Generate GS1 Composite barcode with EAN8 linear component and CC_A 2D component
// Description: Demonstrates how to create a GS1 Composite barcode that combines an EAN‑8 linear symbology with a CC_A 2‑D component, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters to configure both linear and 2‑D components. Developers often need such examples when integrating composite barcode creation into inventory, shipping, or retail applications.
// Prompt: Generate GS1 Composite barcode with linear component EAN8, CC_A 2D component, CodeText "20123451|(10)777" and save PNG.
// Tags: gs1 composite, ean8, cc_a, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode with an EAN‑8 linear component and a CC_A 2‑D component, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_EAN8_CC_A.png");

        // Initialize the barcode generator with GS1 Composite type and the required code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "20123451|(10)777"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text because the composite barcode includes its own data representation.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to be of type CC_A.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use the EAN‑8 symbology.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
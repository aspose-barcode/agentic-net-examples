// Title: Generate GS1 Composite barcode with UPCA linear and CC_B 2D components
// Description: Demonstrates creating a GS1 Composite barcode that combines a UPCA linear component with a CC_B 2‑dimensional component, using Aspose.BarCode for .NET, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure composite symbologies. It shows usage of BarcodeGenerator, EncodeTypes, TwoDComponentType, and image saving options. Developers creating product identifiers, shipping labels, or retail barcodes often need to combine linear and 2‑D components to meet GS1 standards, and this snippet provides a concise reference.
// Prompt: Generate GS1 Composite barcode with linear component UPCA, CC_B 2D component, CodeText "001234567895|(11)240101" and save PNG.
// Tags: gs1 composite, upca, cc_b, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode (UPCA + CC_B) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_UPCA_CC_B.png");

        // Initialize the barcode generator with the GS1 Composite symbology and the required code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "001234567895|(11)240101"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the linear component type as UPCA.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.UPCA;

            // Specify the 2‑D component type as CC_B.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
// Title: Generate GS1 Composite Barcode with UPCA Linear and CC_B 2D Components
// Description: Demonstrates how to create a GS1 Composite barcode that combines a UPCA linear component with a CC_B 2‑dimensional component and saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class to produce composite symbologies. Developers often need to combine linear and 2‑D components for GS1 Composite barcodes in retail and logistics, configuring X‑dimension, code‑text placement, and component types via the Parameters property.
// Prompt: Create a GS1 Composite barcode with UPCA linear component, CC_B 2D component, and save PNG.
// Tags: gs1 composite barcode, upca, cc_b, png, aspose.barcode, barcode generation, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode (UPCA linear + CC_B 2D) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite_UPCA_CC_B.png");

        // GS1 Composite code text: linear part + 2D component data.
        string codeText = "001234567895|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator with the GS1 Composite symbology and the provided code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text because the composite barcode already encodes the data.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component to be of type CC_B.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Set the linear component to use the UPCA symbology.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.UPCA;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
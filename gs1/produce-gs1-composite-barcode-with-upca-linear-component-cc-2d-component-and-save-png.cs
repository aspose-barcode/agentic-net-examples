// Title: Generate a GS1 Composite barcode with UPCA linear and CC_A 2D components
// Description: Demonstrates creating a GS1 Composite barcode that combines a UPCA linear component with a CC_A 2D component, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator with EncodeTypes.GS1CompositeBar. It shows configuring X‑Dimension, hiding linear text, selecting the 2D component type (CC_A) and linear component type (UPCA). Developers working with composite symbologies for retail or logistics can reference this pattern for creating GS1 Composite barcodes in .NET applications.
// Prompt: Produce a GS1 Composite barcode with UPCA linear component, CC_A 2D component, and save PNG.
// Tags: gs1 composite barcode, upca, cc_a, png, aspose.barcode, barcode generation, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode (UPCA + CC_A) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, builds the barcode text, configures the generator, and writes the image.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine output directory relative to current working directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "GS1Composite_UPCA_CC_A.png");

        // Composite barcode text: linear UPCA part + 2D CC_A part, separated by '|'
        // (10)ABCD0123 is an example of an additional data field, (240)0123456789 is another AI.
        string codeText = "001234567895|(10)ABCD0123(240)0123456789";

        // Initialize generator for GS1 Composite barcode with the prepared text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set X‑Dimension to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the linear component's human‑readable text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify that the 2D component should be CC_A
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Specify that the linear component should be UPCA
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.UPCA;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
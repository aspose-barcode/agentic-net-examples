// Title: Generate GS1 Composite barcode with Databar Expanded Stacked linear component and CC_A 2D component
// Description: Demonstrates how to create a GS1 Composite barcode where the linear part uses Databar Expanded Stacked and the 2D part uses CC_A, then saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode composite barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and TwoDComponentType to build GS1 Composite symbols, a common requirement for retail and logistics applications that need both linear and 2D data in a single scan. Developers often need to configure component types, encoding rules, and image output formats for such use cases.
// Prompt: Select Databar Expanded Stacked as linear component and CC_A as 2D component for GS1 Composite generation.
// Tags: gs1 composite, databar expanded stacked, cc_a, png, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a GS1 Composite barcode with specific component types.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures components, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "GS1CompositeDemo");
        if (!Directory.Exists(outputDir))
        {
            // Ensure the directory exists
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "GS1Composite_DatabarExpandedStacked_CC_A.png");

        // GS1 Composite code text: linear part | 2D part
        string codeText = "(01)98898765432106(3202)012345(15)991231|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator with GS1 Composite type and the prepared code text
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set basic visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2;                     // Module size
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None; // Hide human‑readable text

            // Configure the composite components
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.DatabarExpandedStacked; // Linear part
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;               // 2D part
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;                           // Permit non‑GS1 data in 2D component

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
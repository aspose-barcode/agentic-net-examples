// Title: Generate GS1 Composite Barcode with GS1 Code128 Linear and CC_B 2D Components
// Description: Demonstrates how to create a GS1 Composite barcode where the linear component is GS1 Code128 and the 2‑D component is CC_B, then saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on composite barcode creation. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure linear and 2‑D components, a common requirement for developers implementing GS1 standards in retail, logistics, and healthcare applications.
// Prompt: Generate a GS1 Composite barcode using GS1 Code128 as linear component and CC_B as 2D component.
// Tags: gs1 composite, barcode generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a GS1 Composite barcode using GS1 Code128 as the linear component and CC_B as the 2D component.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the output folder, builds the composite barcode content, configures the generator,
    /// and saves the resulting PNG image.
    /// </summary>
    static void Main()
    {
        // Prepare output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "GS1CompositeExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define barcode content:
        //   linearPart – GS1 Code128 data (GTIN‑14 with AI 01)
        //   twoDPart   – 2D component data (sample GS1 AI 10 and AI 240)
        string linearPart = "(01)01234567890128"; // GTIN‑14, valid GS1 AI 01
        string twoDPart = "(10)ABCD0123(240)0123456789"; // Sample GS1 data for 2D component
        string codeText = $"{linearPart}|{twoDPart}";

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "GS1Composite_CC_B.png");

        // Generate GS1 Composite barcode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set basic appearance: module size and hide human‑readable text
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the composite components:
            //   Linear component – GS1 Code128
            //   2D component    – CC_B (a type of PDF417)
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
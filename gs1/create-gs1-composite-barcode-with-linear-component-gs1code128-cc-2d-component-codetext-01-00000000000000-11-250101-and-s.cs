// Title: Generate a GS1 Composite barcode (GS1Code128 + CC_A) and save as PNG
// Description: Demonstrates how to create a GS1 Composite barcode using Aspose.BarCode with a GS1Code128 linear component and a CC_A 2D component, then save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on composite barcode creation. It showcases the use of BarcodeGenerator, EncodeTypes, and TwoDComponentType classes to configure linear and 2‑D components, a common requirement for retail and logistics applications that need GS1‑compliant barcodes. Developers often refer to such samples when integrating barcode generation into .NET solutions.
// Prompt: Create a GS1 Composite barcode with linear component GS1Code128, CC_A 2D component, CodeText "(01)00000000000000|(11)250101" and save PNG.
// Tags: gs1 composite barcode, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating GS1 Composite barcode generation using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite.png");
        // Define the GS1 data string with Application Identifiers
        string codeText = "(01)00000000000000|(11)250101";

        // Initialize the barcode generator with GS1 Composite type and the code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the module (X‑dimension) size in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Hide the human‑readable text
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            // Specify the linear component as GS1Code128
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            // Specify the 2‑D component type as CC_A
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}
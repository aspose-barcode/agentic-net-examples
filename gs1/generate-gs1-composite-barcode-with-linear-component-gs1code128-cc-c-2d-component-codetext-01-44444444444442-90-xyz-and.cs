// Title: Generate GS1 Composite barcode with GS1Code128 linear and CC_C 2D components
// Description: Demonstrates how to create a GS1 Composite barcode using Aspose.BarCode, combining a GS1Code128 linear component with a CC_C 2D component, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on composite symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters to configure linear and 2D components. Developers creating retail, logistics, or inventory solutions often need to generate GS1 Composite barcodes for product identification and scanning efficiency.
// Prompt: Generate GS1 Composite barcode with linear component GS1Code128, CC_C 2D component, CodeText "(01)44444444444442|(90)XYZ" and save PNG.
// Tags: gs1 composite, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode with a GS1Code128 linear component
/// and a CC_C 2D component, then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters,
    /// saves it to disk, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite.png");

        // Initialize the barcode generator with the composite symbology and the required code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)44444444444442|(90)XYZ"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text on the barcode image.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component type to CC_C.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

            // Set the linear component to use the GS1Code128 symbology.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
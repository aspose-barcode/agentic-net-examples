// Title: Generate GS1 Composite barcode with EAN8 linear and CC_A 2D components
// Description: Demonstrates how to create a GS1 Composite barcode that combines an EAN‑8 linear component with a CC_A 2‑dimensional component, and saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class to produce GS1 Composite barcodes. It shows how to configure X‑dimension, hide linear text, select the 2D component type (CC_A) and set the linear component type (EAN8). Developers working with retail, logistics, or inventory systems often need to generate composite barcodes for GS1‑128 applications, and this snippet provides a quick reference for those common tasks.
// Prompt: Generate a GS1 Composite barcode with linear component EAN8, CC_A 2D component, and save PNG.
// Tags: gs1 composite barcode, ean8, cc_a, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode (EAN8 + CC_A) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_EAN8_CC_A.png");

        // GS1 Composite code text: linear part (EAN8) followed by 2D component data.
        string codeText = "20123451|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator for GS1 Composite symbology with the specified code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the linear component's human‑readable text.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component type to CC_A.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component type to EAN8.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN8;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
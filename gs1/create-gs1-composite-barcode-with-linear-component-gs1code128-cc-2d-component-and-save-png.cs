// Title: Generate GS1 Composite barcode with GS1Code128 linear and CC_A 2D components
// Description: This example creates a GS1 Composite barcode that combines a GS1 Code128 linear component with a CC_A 2D component, then saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode composite barcode generation, focusing on the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat output options. Composite barcodes are used in retail and logistics to encode both linear and 2‑D data in a single symbol. Developers often need to configure component types, visual parameters, and save the barcode in common image formats.
// Prompt: Create GS1 Composite barcode with linear component GS1Code128, CC_A 2D component, and save PNG.
// Tags: gs1 composite, barcode, gs1code128, cc_a, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a GS1 Composite barcode with a GS1Code128 linear component
/// and a CC_A 2D component, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the barcode data using Application Identifiers (AIs).
        string codeText = "(01)98898765432106|(10)ABCD0123(240)0123456789";

        // Initialize the generator for the GS1 Composite symbology with the provided data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text because the composite barcode includes its own data representation.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component to be of type CC_A.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to use the GS1Code128 symbology.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Build the full output path for the PNG file.
            string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite.png");

            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved.
            Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
        }
    }
}
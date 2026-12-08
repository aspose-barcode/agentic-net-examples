// Title: Generate GS1 Composite barcode with UPCA linear component and save as PNG
// Description: Demonstrates creating a GS1 Composite barcode, configuring the linear component to UPCA, setting the X‑dimension to 2 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.GS1CompositeBar, adjust barcode parameters such as XDimension and component types, and export the result. Developers working with composite symbologies, linear components, or custom sizing often need these patterns to produce compliant barcodes for packaging and labeling.
// Prompt: Set XDimension.Pixels to 2 for GS1 Composite barcode linear component UPCA and save PNG.
// Tags: gs1 composite, upca, xdimension, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode with a UPCA linear component,
/// sets the X‑dimension to 2 pixels, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_UPCA.png");

        // Initialize the generator with GS1 Composite symbology and sample data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "001234567895|(10)ABCD0123(240)0123456789"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the linear component to use UPCA.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.UPCA;

            // Set the 2‑D component type to CC_A (Composite Component A).
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Save the generated barcode as a PNG file.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
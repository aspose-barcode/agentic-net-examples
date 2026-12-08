// Title: Generate GS1 Composite Barcode with EAN8 Linear Component and Save as PNG
// Description: Demonstrates how to create a GS1 Composite barcode where the linear component is EAN‑8, set the X‑dimension to 1 pixel, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with GS1 Composite symbology. It shows how to configure barcode parameters such as XDimension, CodeText location, linear and 2‑D component types, which are common tasks when generating composite barcodes for packaging and labeling solutions.
// Prompt: Set XDimension.Pixels to 1 for GS1 Composite barcode linear component EAN8 and save PNG.
// Tags: gs1 composite, ean8, xdimension, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode with an EAN‑8 linear component,
/// configures the X‑dimension to 1 pixel, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode,
    /// saves it to a PNG file, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "GS1Composite_EAN8.png");

        // Initialize the barcode generator with GS1 Composite symbology and the required data.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "20123451|(10)ABCD0123(240)0123456789"))
        {
            // Set the X‑dimension of the barcode modules to 1 pixel.
            gen.Parameters.Barcode.XDimension.Pixels = 1;

            // Hide the human‑readable text (code text) on the barcode.
            gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify that the linear component of the composite barcode is EAN‑8.
            gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN8;

            // Specify that the 2‑D component is a CC‑A (Composite Component A) type.
            gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
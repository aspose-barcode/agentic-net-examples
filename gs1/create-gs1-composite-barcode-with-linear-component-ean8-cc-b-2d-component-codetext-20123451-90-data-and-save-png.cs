// Title: Generate GS1 Composite Barcode with EAN8 Linear Component and CC_B 2D Component
// Description: Demonstrates creating a GS1 Composite barcode that combines an EAN‑8 linear symbology with a CC_B 2‑D component, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure GS1 Composite barcodes using the BarcodeGenerator class. It shows setting X‑dimension, disabling code‑text display, selecting linear and 2‑D component types, and exporting the result. Developers working with product identification, inventory, or logistics often need to generate GS1 Composite symbols for packaging and labeling.
// Prompt: Create a GS1 Composite barcode with linear component EAN8, CC_B 2D component, CodeText "20123451|(90)DATA" and save PNG.
// Tags: gs1 composite barcode, ean8, cc_b, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode (EAN8 linear + CC_B 2D) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_EAN8_CC_B.png");

        // The code text follows the GS1 Composite format: linear part |(90) data part.
        string codeText = "20123451|(90)DATA";

        try
        {
            // Initialize the barcode generator with GS1 Composite type and the specified code text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
            {
                // Set the X-dimension (module width) to 2 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Hide the human‑readable text because the composite barcode already encodes the data.
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Configure the 2‑D component to be of type CC_B.
                generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

                // Set the linear component to use the EAN8 symbology.
                generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.EAN8;

                // Allow non‑GS1 encoding if needed (set to false to enforce GS1 rules).
                generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
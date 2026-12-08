// Title: Encode GS1 Composite barcode with AI 17 expiration date using Mode 10
// Description: Demonstrates how to generate a GS1 Composite barcode that includes an expiration date (AI 17) encoded in Mode 10 and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Composite symbology. It shows how to configure the linear and 2‑D components, set X‑dimension, and control code‑text placement using the BarcodeGenerator and related parameter classes. Developers creating GS1‑compliant labels, such as product packaging or logistics tags, can use these APIs to embed AI data like expiration dates.
// Prompt: Encode AI 17 expiration date using Mode 10 with CodeText "(01)12345678901231|(17)260101" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai17, mode10, barcode generation, png, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a GS1 Composite barcode containing AI 17 expiration date using Mode 10.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and saves it as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputPath = "GS1Composite_AI17_Mode10.png";

        try
        {
            // Initialize the generator with GS1 Composite symbology and the required code text.
            using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(17)260101"))
            {
                // Set the module (X‑dimension) size in pixels.
                gen.Parameters.Barcode.XDimension.Pixels = 2;

                // Hide the human‑readable code text.
                gen.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Configure the 2‑D component type (Composite Component A).
                gen.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

                // Configure the linear component type (GS1‑128).
                gen.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

                // Save the generated barcode as a PNG image.
                gen.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
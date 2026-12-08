// Title: Encode lowercase letters in a GS1 Composite barcode and save as PNG
// Description: Demonstrates encoding a GS1 Composite barcode that combines a linear GS1‑Code128 component with a 2‑D component containing lowercase text, then saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category focusing on GS1 Composite barcodes. It shows how to configure the GS1CompositeBar settings, adjust X‑dimension, control CodeText placement, and disable GS1‑only encoding for the 2‑D component. Developers use these APIs to create mixed linear/2‑D barcodes for inventory, shipping, and retail applications where both machine‑readable and human‑readable data are required.
// Prompt: Encode lowercase letters using Mode 0 with CodeText "(01)12345678901231|helloworld" for GS1 Composite barcode and save PNG. Disable GS1CompositeBar.AllowOnlyGS1Encoding for the non-GS1 2D data.
// Tags: gs1 composite, barcode generation, png output, aspose.barcode, encode types, lowercase

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode that includes lowercase characters in the 2‑D component
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures the barcode generator, sets required parameters,
    /// saves the barcode image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite_Lowercase.png");

        // Create a BarcodeGenerator for a GS1 Composite barcode with the specified CodeText.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|helloworld"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text (CodeText) from the image.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to be of type CC‑B (Composite Component B).
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;

            // Set the linear component to use GS1‑Code128 encoding.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 characters (lowercase letters) in the 2‑D component.
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
// Title: Generate GS1 Composite barcode with non‑GS1 data and save as PNG
// Description: Demonstrates creating a GS1 Composite barcode, disabling strict GS1 encoding, embedding linear and 2‑D components, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters to build composite barcodes that combine linear (GS1‑Code128) and 2‑D (CC‑C) components. Developers often need to generate such barcodes for product identification, logistics, and packaging where both human‑readable and machine‑readable data are required.
// Prompt: Set AllowOnlyGS1Encoding to false, encode "(01)12345678901231|NONGS1|DATA" in 2D component of GS1 Composite barcode, then save PNG.
// Tags: gs1 composite, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a GS1 Composite barcode with custom data,
/// disables strict GS1 encoding, and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "GS1Composite.png");

        try
        {
            // Initialize the barcode generator with GS1 Composite symbology and the full data string.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|NONGS1|DATA"))
            {
                // Optional visual settings: set module size and hide the human‑readable text.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Configure the linear component to use GS1‑Code128.
                generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

                // Configure the 2‑D component to use CC‑C (Composite Component).
                generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

                // Allow encoding of data that does not strictly follow GS1 rules.
                generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

                // Save the generated barcode image as a PNG file.
                generator.Save(outputPath, BarCodeImageFormat.Png);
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
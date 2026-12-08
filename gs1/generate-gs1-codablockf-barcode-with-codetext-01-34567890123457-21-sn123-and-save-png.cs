// Title: Generate GS1 Codablock-F barcode and save as PNG
// Description: Demonstrates creating a GS1 Codablock-F barcode using Aspose.BarCode, setting X-dimension, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1CodablockF. Typical use cases include encoding GS1 application identifiers for product identification and serialization, where developers need to generate high‑density 2‑D barcodes for packaging or labeling. The snippet shows setting barcode parameters and exporting the result to a common image format.
// Prompt: Generate a GS1 Codablock-F barcode with CodeText "(01)34567890123457(21)SN123" and save PNG.
// Tags: gs1codablockf, barcode generation, png output, aspose.barcode, encode types, x-dimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Codablock-F barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, configures X-dimension, and writes the barcode to a file.
    /// </summary>
    static void Main()
    {
        // Define the barcode content using GS1 Application Identifiers.
        string codeText = "(01)34567890123457(21)SN123";

        // Determine the output file path in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "GS1CodablockF.png");

        try
        {
            // Initialize the barcode generator with the GS1 Codablock-F symbology and the specified text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CodablockF, codeText))
            {
                // Set the X-dimension (pixel size of the smallest module) to 2 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Save the generated barcode as a PNG image to the output path.
                generator.Save(outputFile, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}
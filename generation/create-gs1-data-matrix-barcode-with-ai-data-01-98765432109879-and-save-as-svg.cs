// Title: Create GS1 Data Matrix barcode and save as SVG
// Description: Demonstrates generating a GS1 Data Matrix barcode with AI data "(01)98765432109879" and exporting it to an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on GS1 Data Matrix symbology. It shows how to configure barcode parameters such as X‑dimension and how to save the generated image in vector SVG format using the BarcodeGenerator class. Developers working with product identification, inventory, or logistics often need to create GS1‑compliant Data Matrix codes and export them for web or print use.
// Prompt: Create a GS1 Data Matrix barcode with AI data "(01)98765432109879" and save as SVG.
// Tags: gs1, datamatrix, barcode, generation, svg, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a GS1 Data Matrix barcode with AI data and saving it as an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path where the SVG file will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1_datamatrix.svg");

        // AI (Application Identifier) data to encode in the GS1 Data Matrix barcode.
        string codeText = "(01)98765432109879";

        // Initialize the barcode generator with GS1 Data Matrix symbology and the specified data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the X-dimension (module size) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            try
            {
                // Save the generated barcode as an SVG image.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle potential errors, such as license restrictions on SVG output.
                Console.WriteLine("Failed to save as SVG. Evaluation license may only support Code39 for SVG.");
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
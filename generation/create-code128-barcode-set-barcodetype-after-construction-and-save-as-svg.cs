// Title: Generate Code128 Barcode and Save as SVG
// Description: Demonstrates creating a Code128 barcode, changing the barcode type after constructing the generator, and exporting the result to an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include creating barcodes for web pages, print media, and inventory systems. Developers often need to switch symbologies after object construction and export the barcode to vector formats like SVG for scalability.
// Prompt: Create a Code128 barcode, set BarcodeType after construction, and save as SVG.
// Tags: code128, barcode, generation, svg, aspose.barcode, encodetypes, barcodelibrary

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its type,
    /// and writes the output to the file system.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output SVG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.svg");

        // Ensure the target directory exists before attempting to save.
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Initialize the barcode generator with a placeholder type (Code39) and dummy text.
        // The actual barcode type will be set after construction.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "Initial"))
        {
            // Change the symbology to Code128 as required by the example.
            generator.BarcodeType = EncodeTypes.Code128;

            // Specify the data to encode in the barcode.
            generator.CodeText = "12345678";

            // Attempt to save the barcode as an SVG file, handling potential evaluation license restrictions.
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a clearer message if the exception is related to evaluation license limitations.
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("A valid license is required for SVG export of this symbology.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}
// Title: Generate a Code39Extended barcode with custom WideNarrowRatio and save as PNG
// Description: Demonstrates creating a Code39FullASCII (Code 39 Extended) barcode, adjusting the wide‑to‑narrow bar ratio to 7, and exporting the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as WideNarrowRatio using the BarcodeGenerator class. Typical use cases include creating high‑density barcodes for inventory, shipping, or product labeling where precise bar width control is required. Developers often need to customize symbology settings and export the barcode to common image formats like PNG.
// Prompt: Produce a Code39Extended barcode, set WideNarrowRatio 7, export PNG.
// Tags: code39, extended, warrenarrowratio, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code39Extended (Full ASCII) barcode with a custom wide‑to‑narrow ratio and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, saves the image, and reports the result.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "Code39FullASCII.png");

        try
        {
            // Initialize the barcode generator with Code39FullASCII symbology and sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
            {
                // Set the wide-to-narrow bar ratio to 7 for higher density
                generator.Parameters.Barcode.WideNarrowRatio = 7;

                // Save the generated barcode as a PNG image
                generator.Save(outputFile, BarCodeImageFormat.Png);
            }

            // Inform the user where the file was saved
            Console.WriteLine($"Barcode saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}
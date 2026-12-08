// Title: Generate a Code39Extended barcode with custom WideNarrowRatio and save as PNG
// Description: Demonstrates creating a Code39FullASCII (Code 39 Extended) barcode, setting the wide-to-narrow bar ratio to 4, and exporting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as WideNarrowRatio for Code 39 Extended symbology. It uses the BarcodeGenerator class and its Parameters property to customize output, a common task for developers needing high‑density barcodes in image formats like PNG.
// Prompt: Create a Code39Extended barcode, configure WideNarrowRatio to 4, then save as PNG.
// Tags: barcode, code39, code39extended, warrenarrowratio, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code 39 Extended (Full ASCII) barcode with a custom wide‑to‑narrow ratio and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39FullASCII.png");

        // Initialize the barcode generator with Code39FullASCII symbology and the data to encode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "ASPOSE"))
        {
            // Set the wide-to-narrow bar ratio to 4 for higher density
            generator.Parameters.Barcode.WideNarrowRatio = 4;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user of the saved file location
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
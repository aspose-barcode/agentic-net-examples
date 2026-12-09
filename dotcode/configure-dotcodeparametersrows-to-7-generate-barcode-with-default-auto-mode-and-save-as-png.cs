// Title: Generate DotCode barcode with 7 rows and save as PNG
// Description: Demonstrates how to configure the DotCode barcode's row count, generate the barcode using the default Auto mode, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with DotCode symbology. It shows how to adjust DotCodeParameters (such as Rows) via the Parameters.Barcode.DotCode property, a common requirement when customizing 2‑D barcodes for packaging, inventory, or tracking applications. Developers often need to modify these parameters to meet specific size or data density constraints before rendering the barcode to various image formats.
// Prompt: Configure DotCodeParameters.Rows to 7, generate barcode with default Auto mode, and save as PNG.
// Tags: dotcode, rows, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates configuring DotCode barcode rows and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, generates a DotCode barcode with 7 rows,
    /// and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the output folder path relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "DotCodeRows7.png");

        try
        {
            // Initialize the barcode generator for DotCode symbology with the desired text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
            {
                // Set the number of rows in the DotCode matrix to 7 (default Auto mode is used for other settings).
                generator.Parameters.Barcode.DotCode.Rows = 7;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}
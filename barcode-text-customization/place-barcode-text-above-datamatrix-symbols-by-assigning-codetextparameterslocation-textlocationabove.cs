// Title: Place Text Above DataMatrix Barcode
// Description: Demonstrates how to position human‑readable text above a DataMatrix barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize CodeTextParameters for barcode symbols. It highlights the use of BarcodeGenerator, EncodeTypes, and CodeLocation to control text placement, a common requirement when creating printable labels or reports that need readable identifiers above the symbol.
// Prompt: Place barcode text above DataMatrix symbols by assigning CodetextParameters.Location = TextLocation.Above.
// Tags: datamatrix, text-above, barcode-generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a DataMatrix barcode with the human‑readable text positioned above the symbol
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, configures the barcode,
    /// and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "DataMatrixAbove.png");

        // Initialize the barcode generator for a DataMatrix symbol with sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample DataMatrix"))
        {
            // Position the human‑readable text above the DataMatrix symbol
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Above;

            // Save the barcode image in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
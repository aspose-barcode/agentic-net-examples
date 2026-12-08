// Title: Generate Multiple MaxiCode Barcodes with Structured Append
// Description: Demonstrates how to configure Structured Append for MaxiCode barcodes, assign unique IDs, and save each barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on MaxiCode symbology and Structured Append configuration. It showcases the use of BarcodeGenerator, MaxiCodeParameters, and image saving with BarCodeImageFormat. Developers working with high‑volume shipping labels or inventory systems often need to split data across multiple MaxiCode symbols, making Structured Append essential.
// Prompt: Configure Structured Append with MaxiCodeParameters.StructuredAppendModeBarcodesCount = 5, assign StructuredAppendModeBarcodeId values, generate each barcode, and save as PNG files.
// Tags: maxicode, structured append, barcode generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a series of MaxiCode barcodes using Structured Append.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates five MaxiCode symbols, each with a unique Structured Append ID, and saves them as PNG files.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working folder.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeOutput");
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDir);

        // Text to encode in each barcode.
        string codeText = "Åspóse.Barcóde©";

        // Generate five barcodes, assigning Structured Append IDs from 1 to 5.
        for (int i = 1; i <= 5; i++)
        {
            // Initialize the barcode generator for MaxiCode symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
            {
                // Set the module size (X dimension) in pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 15;

                // Configure Structured Append: total count of barcodes.
                generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodesCount = 5;
                // Assign the current barcode's ID within the Structured Append sequence.
                generator.Parameters.Barcode.MaxiCode.StructuredAppendModeBarcodeId = i;

                // Build the file path for the current barcode image.
                string filePath = Path.Combine(outputDir, $"MaxiCode_{i}.png");
                // Save the barcode as a PNG image.
                generator.Save(filePath, BarCodeImageFormat.Png);
                // Output the saved file location to the console.
                Console.WriteLine($"Saved {filePath}");
            }
        }
    }
}
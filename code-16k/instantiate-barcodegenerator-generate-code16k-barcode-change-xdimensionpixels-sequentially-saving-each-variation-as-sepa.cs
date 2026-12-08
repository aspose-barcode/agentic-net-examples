// Title: Generate Code16K Barcodes with Varying XDimension Pixels
// Description: Demonstrates how to create a Code 16K barcode using Aspose.BarCode, adjust the XDimension in pixels, and save each variation as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcodes. Developers often need to customize module size (XDimension) for readability or printing requirements; this snippet illustrates how to iterate over different XDimension values and export the results.
// Prompt: Instantiate BarcodeGenerator, generate Code16K barcode, change XDimension.Pixels sequentially, saving each variation as separate PNG files.
// Tags: code16k, xdimension, barcode, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates Code16K barcodes with different XDimension values.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates an output folder, generates a Code16K barcode, varies XDimension.Pixels,
    /// and saves each version as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine and ensure the output directory exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Sample text to encode in the Code 16K barcode
        const string codeText = "Aspose.Barcode";

        // Initialize the barcode generator for Code16K symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Optional: set a default aspect ratio (recommended >8 for Code16K)
            generator.Parameters.Barcode.Code16K.AspectRatio = 10;

            // Generate five variations with XDimension.Pixels values from 1 to 5
            for (int i = 1; i <= 5; i++)
            {
                // Adjust the module width (X dimension) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = i;

                // Build the file name and full path for the current variation
                string filePath = Path.Combine(outputDir, $"Code16K_XDim_{i}.png");

                // Save the barcode image as PNG
                generator.Save(filePath, BarCodeImageFormat.Png);

                // Inform the user about the saved file
                Console.WriteLine($"Saved barcode with XDimension.Pixels={i} to {filePath}");
            }
        }
    }
}
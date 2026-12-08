// Title: Generate Aztec barcode with custom XDimension and save as BMP
// Description: Demonstrates creating an Aztec barcode, setting its X-dimension to 5 pixels, and saving the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Aztec. It shows configuring barcode parameters such as XDimension and exporting the result in BMP format, a common requirement for applications that need high‑resolution, lossless barcode images. Developers working with barcode creation, image output, or custom sizing will find similar examples useful.
// Prompt: Generate an Aztec barcode with XDimension 5 pixels and save as BMP.
// Tags: aztec, barcode, generation, xdimension, bmp, aspose.barcode, image-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode with a specific X-dimension and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, generates the barcode, and saves the file.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the BMP image
        string outputPath = Path.Combine(outputDir, "AztecBarcode.bmp");

        // Initialize the barcode generator with Aztec symbology and sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample Aztec"))
        {
            // Set the X-dimension (module width) to 5 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a BMP file
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}
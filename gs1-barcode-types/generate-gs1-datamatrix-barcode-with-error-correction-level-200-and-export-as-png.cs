// Title: Generate GS1 DataMatrix barcode with ECC200 and save as PNG
// Description: Demonstrates creating a GS1 DataMatrix barcode using Aspose.BarCode, setting the X-dimension and error correction level, and exporting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology with GS1 formatting. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixEccType classes to configure barcode parameters such as X-dimension and ECC level. Developers often need to generate GS1 DataMatrix codes for product identification and supply chain applications, requiring specific error correction and image output formats.
// Prompt: Generate a GS1 DataMatrix barcode with error correction level 200 and export as PNG.
// Tags: datamatrix, gs1, barcode generation, png, error correction, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode with ECC200 and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the program. Creates the barcode, configures parameters, and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the system temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "GS1DataMatrix.png");

        // Initialize the barcode generator for GS1 DataMatrix with the sample data string
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)12345678901231"))
        {
            // Set the X-dimension (module size) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure DataMatrix error correction level to ECC200
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}
// Title: Create Data Matrix barcode with ECC 100 and auto encode mode, saved as PNG
// Description: Demonstrates generating a Data Matrix barcode using Aspose.BarCode, configuring the ECC level to 100 and automatic encoding, then saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class together with the Parameters property to customize barcode settings such as error correction (ECC) and encoding mode. Typical use cases include creating high‑density Data Matrix symbols for inventory, tracking, or packaging applications where specific ECC levels are required. Developers often need quick, programmatic ways to produce barcodes in common image formats like PNG.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EccType set to DataMatrixEccType.Ecc100, EncodeMode set to Auto, and save as PNG.
// Tags: data matrix, barcode generation, ecc100, auto encode, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Data Matrix barcode with specific ECC and encoding settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode parameters, generates the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix.png");

        // Create a BarcodeGenerator for Data Matrix symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Set the error correction level to ECC 100 (maximum redundancy).
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc100;

            // Enable automatic selection of the optimal encoding mode.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Auto;

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode saved to {outputPath}");
    }
}
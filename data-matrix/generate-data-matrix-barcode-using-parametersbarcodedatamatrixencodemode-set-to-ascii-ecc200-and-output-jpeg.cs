// Title: Generate Data Matrix barcode with ASCII encoding and ECC200, saved as JPEG
// Description: Demonstrates how to create a Data Matrix barcode using Aspose.BarCode, configure ASCII encode mode and ECC200 error correction, and save the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with Data Matrix symbology. It shows how to set specific Data Matrix parameters such as EncodeMode and EccType, adjust the X‑dimension, and export the result to a common image format. Developers working with 2‑D barcodes for inventory, tracking, or packaging can reference this pattern for quick implementation.
// Prompt: Generate a Data Matrix barcode using Parameters.Barcode.DataMatrix.EncodeMode set to ASCII, ECC200, and output JPEG.
// Tags: datamatrix, ascii, ecc200, jpeg, generation, aspnet, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with ASCII encoding and ECC200 error correction,
/// then saving it as a JPEG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator,
    /// saves the barcode image, and writes the output path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine a temporary folder for output and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting JPEG file
        string outputPath = Path.Combine(outputDir, "DataMatrix_ASCII_ECC200.jpg");

        // Initialize the generator with Data Matrix symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleText"))
        {
            // Set ASCII encoding mode for Data Matrix
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ASCII;

            // Use ECC200 error correction level
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Define the size of a single module (pixel size)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
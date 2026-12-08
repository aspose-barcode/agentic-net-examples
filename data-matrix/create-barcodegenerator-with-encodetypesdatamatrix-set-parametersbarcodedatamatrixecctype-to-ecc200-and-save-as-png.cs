// Title: Generate DataMatrix ECC200 Barcode and Save as PNG
// Description: Demonstrates how to create a DataMatrix barcode with ECC200 error correction using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.DataMatrix and configuring DataMatrix parameters such as EccType. Developers often need to generate DataMatrix barcodes for inventory, tracking, or labeling, and this snippet shows the typical workflow: instantiate the generator, set ECC200 error correction, and export the image in a common format.
// Prompt: Create a BarcodeGenerator with EncodeTypes.DataMatrix, set Parameters.Barcode.DataMatrix.EccType to ECC200, and save as PNG.
// Tags: datamatrix, ecc200, barcode generation, png, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode with ECC200 error correction and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "DataMatrix_ECC200.png");

        // Create a BarcodeGenerator for DataMatrix with the sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the DataMatrix error correction level to ECC200.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}
// Title: Generate a Data Matrix barcode and save as PNG
// Description: Demonstrates creating a Data Matrix barcode with a specific version and X‑dimension, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure barcode parameters such as EncodeTypes, DataMatrixVersion, and XDimension using the BarcodeGenerator class. Typical use cases include generating machine‑readable tags for inventory, packaging, or tracking systems where a compact Data Matrix symbol is required. Developers often need to adjust version and module size to meet size constraints and readability standards.
// Prompt: Create a Data Matrix barcode using Parameters.Barcode.DataMatrix.Version set to DataMatrixVersion.ECC200_20x20, set Parameters.Barcode.XDimension.Pixels to 3, and save as PNG. Use a fitting short ASCII payload.
// Tags: data matrix, barcode generation, png, aspose.barcode, encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix.png");

        // Create a BarcodeGenerator for Data Matrix with a short ASCII payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ABC123"))
        {
            // Set the Data Matrix version to 20x20 modules (ECC200).
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_20x20;

            // Set the X-dimension (module size) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}
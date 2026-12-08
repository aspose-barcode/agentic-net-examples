// Title: Generate a 20x20 Data Matrix barcode and save as PNG
// Description: This example creates a Data Matrix barcode with a 20x20 ECC200 module size using a short ASCII payload and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Data Matrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixVersion to configure barcode parameters, a common task for developers needing compact, high‑density barcodes in applications such as inventory tracking, product labeling, and data encoding. This snippet belongs to a collection of examples illustrating barcode creation, customization, and image export using the Aspose.BarCode API.
// Prompt: Create a Data Matrix barcode setting Parameters.Barcode.DataMatrix.Version to DataMatrixVersion.ECC200_20x20, and save as PNG. Use a fitting short ASCII payload.
// Tags: data matrix, barcode generation, png, aspose.barcode, datamatrix version, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Data Matrix barcode with a specific version and save it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its version, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix20x20.png");

        // Initialize the barcode generator with Data Matrix symbology and a short ASCII payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ABC123"))
        {
            // Set the Data Matrix version to a 20x20 ECC200 matrix.
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_20x20;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}
// Title: Generate Data Matrix barcode with specific version and X-dimension
// Description: Demonstrates creating a Data Matrix barcode, configuring the ECC200 20x20 version and a pixel X-dimension of 2, then saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. It shows typical steps such as setting barcode parameters (e.g., DataMatrix.Version, XDimension), encoding a short ASCII payload, and exporting the result in a common image format. Developers working on inventory labeling, product tracking, or any application requiring Data Matrix symbols will find this pattern useful.
// Prompt: Create a Data Matrix barcode setting Parameters.Barcode.DataMatrix.Version to DataMatrixVersion.ECC200_20x20, set Parameters.Barcode.XDimension.Pixels to 2, and save as PNG. Use a fitting short ASCII payload.
// Tags: datamatrix, barcode, generation, png, aspose.barcode, xdimension, version

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with a specific version and X-dimension,
/// then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.png");

        // Create a BarcodeGenerator for Data Matrix symbology with a short ASCII payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ABC123"))
        {
            // Set the X-dimension (module size) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Specify the Data Matrix version to ECC200 20x20 modules.
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_20x20;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
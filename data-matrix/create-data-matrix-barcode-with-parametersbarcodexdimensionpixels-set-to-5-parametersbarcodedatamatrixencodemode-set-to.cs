// Title: Generate Data Matrix barcode with custom XDimension and ECC200
// Description: This example creates a Data Matrix barcode, sets the X-dimension to 5 pixels, uses Text encode mode and ECC200 error correction, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Data Matrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters property to configure XDimension, EncodeMode, and ECC type. Typical for developers needing to produce high‑density 2‑D barcodes for packaging, inventory, or tracking applications.
// Prompt: Create Data Matrix barcode with Parameters.Barcode.XDimension.Pixels set to 5, Parameters.Barcode.DataMatrix.EncodeMode set to Text, ECC200, and save as PNG.
// Tags: data matrix, barcode generation, png, xdimension, ecc200, aspose.barcode, barcode symbology, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with specific parameters
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrix.png");

        // Create a BarcodeGenerator for Data Matrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample Text"))
        {
            // Set the X-dimension (module size) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Configure the Data Matrix encode mode to Text.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Text;

            // Use ECC200 error correction for higher reliability.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}
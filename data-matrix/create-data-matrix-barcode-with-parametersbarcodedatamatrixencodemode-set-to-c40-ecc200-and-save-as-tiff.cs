// Title: Generate Data Matrix barcode with C40 encoding and ECC200, saved as TIFF
// Description: Demonstrates creating a Data Matrix barcode using Aspose.BarCode, setting the encode mode to C40 and error correction level to ECC200, then saving the image as a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. It shows typical usage of the Parameters.Barcode.DataMatrix properties to configure encoding mode and error correction, a common requirement for developers needing high‑density, machine‑readable Data Matrix symbols in various output formats.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to C40, ECC200, and save as TIFF.
// Tags: data matrix, barcode, encode mode, c40, ecc200, tiff, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with C40 encoding and ECC200 error correction,
/// then saves the result as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "DataMatrixC40.tiff");

        // Create a BarcodeGenerator for Data Matrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the Data Matrix encoding mode to C40.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.C40;

            // Set the error correction type to ECC200.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Save the generated barcode as a TIFF image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}
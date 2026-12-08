// Title: Generate Data Matrix barcode with ANSIX12 encoding and ECC200 error correction
// Description: This example creates a Data Matrix barcode using the ANSIX12 encode mode and ECC200 error correction, then saves it as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Data Matrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and DataMatrixEccType to configure encoding mode and error correction level. Typical scenarios include creating Data Matrix codes for inventory tracking, shipping labels, and product identification. Developers often need to customize these parameters to meet industry standards and ensure reliable scanning.
// Prompt: Generate a Data Matrix barcode using Parameters.Barcode.DataMatrix.EncodeMode set to ANSIX12, ECC200, and save as PNG.
// Tags: data matrix,ansix12,ecc200,barcode generation,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with ANSIX12 encoding and ECC200 error correction,
/// then saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_ANSIX12_ECC200.png");

        // Create a BarcodeGenerator for Data Matrix with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "1234567890"))
        {
            // Set the Data Matrix encoding mode to ANSIX12.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ANSIX12;

            // Set the error correction type to ECC200.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
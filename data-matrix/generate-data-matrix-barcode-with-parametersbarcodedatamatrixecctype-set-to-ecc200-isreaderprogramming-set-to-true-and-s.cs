// Title: Generate Data Matrix barcode with ECC200 and Reader Programming, saved as JPEG
// Description: This example creates a Data Matrix barcode using ECC200 error correction, enables reader programming, and saves the image as a JPEG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Data Matrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and Parameters to configure error correction (EccType) and reader programming. Typical scenarios include producing high‑density barcodes for packaging, inventory, or tracking where ECC200 ensures data integrity and reader programming customizes scanner behavior. Developers often reference this pattern when automating barcode creation in .NET applications.
// Prompt: Generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.EccType set to ECC200, IsReaderProgramming set to true, and save as JPEG.
// Tags: data matrix, barcode generation, ecc200, reader programming, jpeg, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that demonstrates generating a Data Matrix barcode
/// with ECC200 error correction and reader programming enabled.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, saves it as JPEG, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output JPEG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_ECC200_ReaderProgramming.jpg");

        // Initialize the barcode generator for Data Matrix symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Set the error correction level to ECC200.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Enable reader programming to embed additional instructions for scanners.
            generator.Parameters.Barcode.DataMatrix.IsReaderProgramming = true;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
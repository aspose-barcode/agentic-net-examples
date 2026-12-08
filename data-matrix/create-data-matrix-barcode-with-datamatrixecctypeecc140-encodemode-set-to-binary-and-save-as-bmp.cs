// Title: Generate Data Matrix barcode with ECC 140 and binary encoding
// Description: Demonstrates creating a Data Matrix barcode using Aspose.BarCode with ECC 140 error correction and binary mode, then saving it as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Data Matrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrix-specific parameters such as EncodeMode and EccType. Developers often need to generate high‑density Data Matrix codes with specific error correction levels for inventory, tracking, or packaging applications.
// Prompt: Create a Data Matrix barcode with DataMatrixEccType.Ecc140, EncodeMode set to Binary, and save as BMP.
// Tags: datamatrix, ecc140, binary, bmp, aspose.barcode, barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with ECC 140 error correction and binary encoding, saved as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_Ecc140_Binary.bmp");

        // Sample binary data to encode
        byte[] data = new byte[] { 0xFF, 0xFE, 0xFD, 0xFC };

        // Initialize the barcode generator for Data Matrix symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the binary data as the code text
            generator.SetCodeText(data);

            // Configure Data Matrix specific parameters
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc140;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
// Title: Generate Data Matrix barcode with ANSIX12 encoding and save as BMP
// Description: Demonstrates how to create a Data Matrix barcode using the ANSIX12 encode mode and save the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with Data Matrix symbology. It shows how to configure encoding options such as DataMatrixEncodeMode, a common requirement when generating barcodes for industry-standard data formats. Developers looking for code samples on setting specific encode modes and exporting to bitmap formats will find this useful.
// Prompt: Generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to ANSIX12, and save as BMP.
// Tags: datamatrix, ansix12, encode mode, bmp, barcode generation, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode using ANSIX12 encoding and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures encoding, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_ANSIX12.bmp");

        // Initialize the barcode generator with Data Matrix type and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "123456"))
        {
            // Set the Data Matrix encode mode to ANSIX12
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ANSIX12;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}
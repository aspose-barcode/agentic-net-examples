// Title: Create Data Matrix barcode with ECI encoding and save as PNG
// Description: Demonstrates how to generate a Data Matrix barcode using ECI encoding (UTF-8) and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on configuring symbology-specific parameters such as EncodeMode and ECIEncoding. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce high‑quality barcode images. Developers often need to customize encoding settings for international text support and export the graphics in common formats like PNG.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to ECI, set Parameters.Barcode.DataMatrix.ECIEncoding to ECIEncodings.UTF8, and save as PNG.
// Tags: data matrix, eci encoding, png, barcode generation, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Data Matrix barcode with ECI (UTF‑8) encoding and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_ECI.png");

        // Initialize the barcode generator for Data Matrix symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Hello World"))
        {
            // Set the Data Matrix encode mode to ECI to enable character set specification.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI;

            // Specify UTF‑8 as the ECI encoding for the barcode content.
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}
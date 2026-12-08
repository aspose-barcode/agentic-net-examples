// Title: Create Data Matrix barcode with ANSIX12 encode mode and custom aspect ratio
// Description: Demonstrates how to generate a Data Matrix barcode using Aspose.BarCode, set the encode mode to ANSIX12, adjust the aspect ratio, and save the result as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Data Matrix symbology configuration. It shows how to use the BarcodeGenerator class together with the Parameters.Barcode.DataMatrix properties such as EncodeMode and AspectRatio. Developers often need to customize encoding schemes and image dimensions when integrating Data Matrix barcodes into inventory, shipping, or tracking systems.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to ANSIX12, AspectRatio set to 1.2, and save as TIFF.
// Tags: datamatrix, ansix12, aspectratio, tiff, generation, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with ANSIX12 encoding,
/// a custom aspect ratio, and saves it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix_ansix12.tif");

        // Initialize the barcode generator for Data Matrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "123456"))
        {
            // Set the encoding mode to ANSIX12.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ANSIX12;

            // Adjust the aspect ratio of the generated barcode.
            generator.Parameters.Barcode.DataMatrix.AspectRatio = 1.2f;

            // Save the generated barcode image as a TIFF file.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine("Data Matrix barcode saved to: " + outputPath);
    }
}
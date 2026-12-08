// Title: Generate DataMatrix Barcode with Unicode Text in ECI Mode
// Description: Demonstrates creating a DataMatrix barcode containing Chinese characters using ECI encoding (UTF-8) and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DataMatrix symbology with ECI (Extended Channel Interpretation) encoding. It showcases the use of BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and ECIEncodings classes to produce Unicode barcodes, a common requirement for internationalized applications.
// Prompt: Generate a DataMatrix barcode with Unicode text "北京北京" in ECI mode, set DataMatrix.ECIEncoding to UTF8, save as PNG.
// Tags: datamatrix, eci, unicode, utf8, png, aspnet, aspnet-barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode with Unicode text using ECI encoding and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_ECI.png");

        // The Unicode text to encode in the barcode (Chinese characters).
        string codeText = "北京北京";

        // Initialize the barcode generator for DataMatrix symbology with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Set the DataMatrix encoding mode to ECI (Extended Channel Interpretation).
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI;

            // Specify UTF-8 as the ECI encoding to correctly represent Unicode characters.
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}
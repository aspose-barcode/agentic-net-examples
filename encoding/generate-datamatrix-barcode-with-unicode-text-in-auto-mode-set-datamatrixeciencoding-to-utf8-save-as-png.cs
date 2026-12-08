// Title: Generate DataMatrix barcode with Unicode characters
// Description: Demonstrates creating a DataMatrix barcode containing Unicode emoji characters and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DataMatrix symbology settings such as EncodeMode and ECIEncoding. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes with Unicode text, a common requirement for internationalized applications and product labeling.
// Prompt: Generate a DataMatrix barcode with Unicode text "😀🚀🌟" in Auto mode, set DataMatrix.ECIEncoding to UTF8, save as PNG.
// Tags: datamatrix, barcode, generation, unicode, png, aspnet, eciencoding, encode-mode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode containing Unicode emoji characters and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixUnicode.png");

        // Initialize the barcode generator with DataMatrix symbology and the Unicode text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "😀🚀🌟"))
        {
            // Set the DataMatrix encoding mode to Auto
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Auto;

            // Specify UTF-8 as the ECI encoding to correctly handle Unicode characters
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}
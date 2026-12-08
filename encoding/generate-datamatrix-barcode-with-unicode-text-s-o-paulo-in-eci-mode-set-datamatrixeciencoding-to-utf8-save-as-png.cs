// Title: Generate DataMatrix barcode with Unicode text in ECI mode
// Description: Demonstrates creating a DataMatrix barcode containing the Unicode string "São Paulo", using ECI encoding to preserve characters, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DataMatrix symbology with Extended Channel Interpretation (ECI) support. It shows how to configure the DataMatrixEncodeMode to ECI, set the desired character encoding (UTF‑8), and export the barcode to a common image format. Developers working with international text, QR/DataMatrix codes, or needing precise encoding control will find these patterns useful.
// Prompt: Generate a DataMatrix barcode with Unicode text "São Paulo" in ECI mode, set DataMatrix.ECIEncoding to UTF8, save as PNG.
// Tags: datamatrix, eci, generation, png, barcodegenerator, parameters, unicode, utf8

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with Unicode text using ECI encoding and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures ECI mode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrix_ECI.png");

        // Initialize the barcode generator for DataMatrix symbology with the Unicode text "São Paulo".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "São Paulo"))
        {
            // Enable Extended Channel Interpretation (ECI) mode to support Unicode characters.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI;

            // Specify UTF-8 as the character encoding for the ECI mode.
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}
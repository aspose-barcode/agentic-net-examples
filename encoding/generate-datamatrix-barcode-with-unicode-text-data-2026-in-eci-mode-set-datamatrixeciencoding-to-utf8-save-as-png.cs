// Title: Generate DataMatrix barcode with Unicode text in ECI mode
// Description: Demonstrates creating a DataMatrix barcode containing Unicode characters using ECI encoding (UTF‑8) and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DataMatrix symbology with Extended Channel Interpretation (ECI). It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to embed Unicode data, a common requirement for internationalized product labeling, inventory tracking, and document automation. Developers often need to configure ECI settings to ensure correct character set handling when generating 2‑D barcodes.
// Prompt: Generate a DataMatrix barcode with Unicode text "Data©2026" in ECI mode, set DataMatrix.ECIEncoding to UTF8, save as PNG.
// Tags: datamatrix, eci, unicode, png, aspose.barcode, barcode generation, utf8

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a DataMatrix barcode with Unicode text using ECI encoding and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name and the text to encode (includes a Unicode copyright symbol).
        const string outputPath = "DataMatrix.png";
        const string codeText = "Data©2026";

        // Initialize the barcode generator for DataMatrix symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Enable ECI (Extended Channel Interpretation) mode to support Unicode characters.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI;

            // Set the ECI encoding to UTF‑8, ensuring proper representation of the Unicode text.
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to {outputPath}");
    }
}
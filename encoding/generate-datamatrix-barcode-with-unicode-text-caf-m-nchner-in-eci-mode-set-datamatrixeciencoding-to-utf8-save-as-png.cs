// Title: Generate DataMatrix barcode with Unicode text in ECI mode
// Description: This example creates a DataMatrix barcode containing Unicode characters, configures ECI encoding to UTF-8, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation of DataMatrix symbology using ECI (Extended Channel Interpretation) to support Unicode text. The example utilizes BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode classes, showing how developers can embed international characters in barcodes for labeling, packaging, and inventory systems where UTF‑8 encoding is required.
// Prompt: Generate a DataMatrix barcode with Unicode text "Café Münchner" in ECI mode, set DataMatrix.ECIEncoding to UTF8, save as PNG.
// Tags: datamatrix, eci, unicode, png, aspose.barcode, barcode generation, utf8

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a DataMatrix barcode with Unicode text using ECI encoding and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "DataMatrix_ECI.png");

        // Initialize the barcode generator with DataMatrix symbology and the Unicode text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Café Münchner"))
        {
            // Configure the DataMatrix to use ECI (Extended Channel Interpretation) mode.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI;

            // Set the ECI encoding to UTF-8 to correctly represent Unicode characters.
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}
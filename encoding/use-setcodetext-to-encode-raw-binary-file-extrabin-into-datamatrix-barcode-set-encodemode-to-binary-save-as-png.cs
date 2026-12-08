// Title: Encode binary file to DataMatrix barcode using Aspose.BarCode
// Description: Demonstrates how to read a raw binary file, encode its contents into a DataMatrix barcode, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology with binary encoding. It showcases the use of BarcodeGenerator, setting EncodeMode to Binary, and saving the barcode image. Developers working with low‑level data encoding, inventory tags, or QR‑like matrix codes will find this pattern useful for converting arbitrary binary data into scannable barcodes.
// Prompt: Use SetCodeText to encode raw binary file "extra.bin" into a DataMatrix barcode, set EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary encoding, barcode generation, png output, aspose.barcode, setcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding a binary file into a DataMatrix barcode and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads "extra.bin", generates a DataMatrix barcode with binary encoding, and writes "datamatrix.png".
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        const string inputPath = "extra.bin";
        const string outputPath = "datamatrix.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Read the entire binary file into a byte array
        byte[] data = File.ReadAllBytes(inputPath);

        // Initialize the barcode generator for DataMatrix symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the barcode's data from the raw byte array
            generator.SetCodeText(data);

            // Configure the DataMatrix encoder to treat the data as binary
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode image has been created
        Console.WriteLine($"DataMatrix barcode saved to {outputPath}");
    }
}
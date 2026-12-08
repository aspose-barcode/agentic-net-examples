// Title: Encode binary data into DataMatrix barcode using Aspose.BarCode
// Description: Demonstrates how to encode a raw byte array as binary data into a DataMatrix barcode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on setting barcode content from raw binary arrays and configuring encoding modes. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to produce DataMatrix symbols, a common requirement for applications needing compact machine-readable data storage. Developers often need to generate binary-encoded DataMatrix barcodes for inventory, tracking, or authentication purposes.
// Prompt: Use SetCodeText to encode raw binary array {0xAA,0xBB,0xCC,0xDD,0xEE} into a DataMatrix barcode, set EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, png, aspose.barcodes, setcodetext, datamatrixencodemode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding a raw binary array into a DataMatrix barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the raw binary data to encode.
        byte[] data = new byte[] { 0xAA, 0xBB, 0xCC, 0xDD, 0xEE };

        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrixBinary.png");

        // Create a BarcodeGenerator for the DataMatrix symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the barcode content using the raw binary array.
            generator.SetCodeText(data);

            // Configure the DataMatrix encoder to treat the input as binary data.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}
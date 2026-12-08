// Title: Encode binary data into a DataMatrix barcode and save as PNG
// Description: Demonstrates how to use Aspose.BarCode to encode a raw byte array as a DataMatrix barcode using binary encode mode and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to create DataMatrix symbols from binary data. Typical use cases include encoding binary payloads such as identifiers, cryptographic hashes, or small files for printing or scanning. Developers often need to set the code text from a byte array, choose the appropriate encode mode, and export the barcode to common image formats.
// Prompt: Use SetCodeText to encode raw binary array {0xDE,0xAD,0xBE,0xEF} into a DataMatrix barcode, set EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a DataMatrix barcode from a raw binary array
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "datamatrix.png");

        // Prepare the raw binary data to be encoded.
        byte[] rawData = { 0xDE, 0xAD, 0xBE, 0xEF };

        // Create a BarcodeGenerator for the DataMatrix symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the code text using the binary byte array.
            generator.SetCodeText(rawData);

            // Configure the DataMatrix encoder to treat the input as binary data.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}
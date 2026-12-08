// Title: Encode binary data to DataMatrix barcode and save as PNG
// Description: Demonstrates how to encode a byte array as binary data into a DataMatrix barcode using Aspose.BarCode, then save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DataMatrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to embed raw binary payloads. Typical scenarios include encoding product identifiers, binary keys, or compact data for inventory and tracking systems. Developers often need to set the code text from a byte array and select Binary encode mode before exporting the barcode image.
// Prompt: Encode binary data from stream bytes 0x99,0xAA,0xBB,0xCC into a DataMatrix barcode using SetCodeText, set DataMatrix.EncodeMode to Binary, save as PNG.
// Tags: datamatrix, binary, encode, png, aspose.barcodes, barcode generation

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataMatrix barcode from binary data and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Prepare binary data in a memory stream
        byte[] data = new byte[] { 0x99, 0xAA, 0xBB, 0xCC };
        using (var stream = new MemoryStream())
        {
            // Write the binary data to the stream and reset position for reading
            stream.Write(data, 0, data.Length);
            stream.Position = 0;

            // Read the bytes back from the stream into a buffer
            byte[] buffer = new byte[stream.Length];
            stream.Read(buffer, 0, buffer.Length);

            // Create a DataMatrix barcode generator
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
            {
                // Set the binary code text from the byte array
                generator.SetCodeText(buffer);

                // Configure the DataMatrix encoder to treat the data as binary
                generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

                // Define the output file path and save the barcode as a PNG image
                string outputPath = Path.Combine(Environment.CurrentDirectory, "datamatrix.png");
                generator.Save(outputPath, BarCodeImageFormat.Png);

                // Inform the user where the file was saved
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
    }
}
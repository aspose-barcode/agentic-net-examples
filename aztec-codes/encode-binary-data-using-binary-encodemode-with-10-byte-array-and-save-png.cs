// Title: Encode binary data into a DataMatrix barcode and save PNG
// Description: Demonstrates how to encode a 10‑byte binary array using DataMatrix's Binary EncodeMode and generate a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to embed raw binary data. Developers often need to create machine‑readable tags for inventory, tracking, or authentication where binary payloads are required.
// Prompt: Encode binary data using Binary EncodeMode with a 10‑byte array and save PNG.
// Tags: datamatrix, binary, encode, png, aspnet, aspnetcore, aspnet5, barcode, generation, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates encoding binary data into a DataMatrix barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a DataMatrix barcode from a 10‑byte array using Binary encode mode.
    /// </summary>
    static void Main()
    {
        // Initialize a 10‑byte array with incremental values 0‑9.
        byte[] binaryData = new byte[10];
        for (int i = 0; i < binaryData.Length; i++)
        {
            binaryData[i] = (byte)i;
        }

        // Define the output file name.
        string outputFile = "binaryDataMatrix.png";

        // Create a BarcodeGenerator for DataMatrix symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the binary data as the code text.
            generator.SetCodeText(binaryData);
            // Configure the DataMatrix to use Binary encode mode.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;
            // Optional: set human‑readable text displayed below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Binary Data";
            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Barcode image saved to {outputFile}");
    }
}
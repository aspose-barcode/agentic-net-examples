// Title: Save Barcode as PNG to Azure CloudBlob Stream
// Description: Demonstrates generating a Code128 barcode and saving it as a PNG image directly to a stream, which can be a CloudBlob stream for Azure storage.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes and BarCodeImageFormat to create barcodes and write them to output streams. Typical use cases include saving barcodes to cloud storage services such as Azure Blob Storage, where the stream is provided by the storage SDK. Developers working with barcode generation and cloud integration often need to write images directly to streams without intermediate files.
// Prompt: Use BarcodeGenerator.Save overload to write a PNG image to a CloudBlob stream for Azure storage.
// Tags: barcode symbology, generation, png, azure, cloudblob, stream, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as a PNG image to a stream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode and writes it to a file stream that can be replaced with an Azure CloudBlob stream.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string codeText = "12345678";

        // In a real Azure environment you would obtain a CloudBlob stream.
        // Since Azure SDK is not available in this runner, we use a local file stream as a substitute.
        // Replace the FileStream with the CloudBlob stream when integrating with Azure.
        string outputPath = "barcode.png";

        // Create a writable stream (FileStream used here as a stand‑in for CloudBlob stream).
        using (FileStream cloudBlobStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize the barcode generator with Code128 symbology and the desired text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save the generated barcode as a PNG image directly to the stream.
                generator.Save(cloudBlobStream, BarCodeImageFormat.Png);
            }
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputPath)}");
    }
}
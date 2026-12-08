// Title: Barcode stream to Azure Blob storage integration test
// Description: Demonstrates generating a Code128 barcode, obtaining it as a PNG stream, and writing that stream to a file (simulating Azure Blob storage upload) for integration testing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcode images in memory. Typical use cases include saving barcodes to cloud storage, databases, or transmitting them over network streams. Developers often need to capture the image as a stream for direct upload to services like Azure Blob Storage without intermediate files.
// Prompt: Write integration test ensuring barcode image stream can be directly written to Azure Blob storage.
// Tags: code128, barcode generation, png, aspose.barcode, aspose.barcode.generation, azure blob storage, integration test

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a barcode and writing its image stream to storage, suitable for integration testing with Azure Blob Storage.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, saves it to a memory stream in PNG format, and writes the stream to a temporary file (simulating Azure Blob upload).
    /// </summary>
    static void Main()
    {
        // Define the barcode data to encode
        string codeText = "Test123";

        // Create a temporary file path to simulate Azure Blob storage write
        string localPath = Path.Combine(Path.GetTempPath(), "barcode_integration_test.png");

        // Generate the barcode and capture the image in a memory stream
        using (MemoryStream barcodeStream = new MemoryStream())
        {
            // Initialize the generator with Code128 symbology and the desired text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save the barcode directly to the memory stream in PNG format
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset the stream position to the beginning before reading
            barcodeStream.Position = 0;

            // Write the stream contents to a local file (acts as a stand‑in for Azure Blob upload)
            using (FileStream file = new FileStream(localPath, FileMode.Create, FileAccess.Write))
            {
                barcodeStream.CopyTo(file);
            }

            // Example code for uploading the stream to Azure Blob Storage (commented out because Azure SDK is not referenced)
            /*
            // using Azure.Storage.Blobs;
            // string connectionString = "<your_connection_string>";
            // string containerName = "barcodes";
            // string blobName = "barcode.png";
            // BlobContainerClient container = new BlobContainerClient(connectionString, containerName);
            // container.CreateIfNotExists();
            // BlobClient blob = container.GetBlobClient(blobName);
            // barcodeStream.Position = 0; // Ensure stream is at beginning
            // blob.Upload(barcodeStream, overwrite: true);
            */

            // Output the location of the written file for verification
            Console.WriteLine($"Barcode image written to: {localPath}");
        }
    }
}
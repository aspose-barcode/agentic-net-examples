// Title: Render Code128 barcode to PNG stream and upload to Azure Blob storage
// Description: Demonstrates generating a Code128 barcode, saving it as a PNG image in a memory stream, and uploading it directly to an Azure Blob storage container (simulated by saving locally).
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class to create barcodes, the BarCodeImageFormat enum for image output, and typical workflows for streaming barcode images to external services such as Azure Blob storage. Developers often need to generate barcodes on-the-fly and store them in cloud storage without writing intermediate files.
// Prompt: Render barcode to a PNG stream and upload directly to an Azure Blob storage container.
// Tags: code128, barcode generation, png, azure blob, aspose.barcode, streaming

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation and upload to Azure Blob storage.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, writes it to a PNG memory stream, and uploads it (simulated) to Azure Blob storage.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string codeText = "12345678";

        // Create a BarcodeGenerator for Code128 symbology with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Prepare a memory stream to hold the PNG image.
            using (MemoryStream barcodeStream = new MemoryStream())
            {
                // Save the generated barcode into the memory stream in PNG format.
                generator.Save(barcodeStream, BarCodeImageFormat.Png);

                // Reset stream position to the beginning before reading.
                barcodeStream.Position = 0;

                // ----- Azure Blob upload (real implementation) -----
                // In a production environment you would use Azure.Storage.Blobs:
                // var blobClient = new BlobClient(connectionString, containerName, blobName);
                // barcodeStream.Position = 0;
                // blobClient.Upload(barcodeStream, overwrite: true);
                // ----------------------------------------------------

                // Simulate the upload by writing the stream to a local file.
                string localPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");
                using (FileStream fileStream = new FileStream(localPath, FileMode.Create, FileAccess.Write))
                {
                    barcodeStream.CopyTo(fileStream);
                }

                Console.WriteLine($"Barcode saved to {localPath}");
            }
        }
    }
}
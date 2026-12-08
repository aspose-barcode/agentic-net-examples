// Title: Extract barcode from an image fetched from Azure Blob storage
// Description: Demonstrates how to generate a QR code image, simulate fetching it from Azure Blob storage, and use Aspose.BarCode to recognize the barcode type and text.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class for decoding various symbologies. Typical use cases include reading barcodes from files stored in cloud services such as Azure Blob Storage. Developers often need to retrieve images, verify existence, and extract barcode information for inventory, tracking, or data entry workflows.
// Prompt: Fetch image from Azure Blob storage and extract barcode type and code text.
// Tags: barcode recognition, azure blob storage, qrcode, decode, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a QR code, simulates retrieving it from Azure Blob storage,
/// and extracts the barcode type and data using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated image
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a sample QR code image locally
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "HelloWorld"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // In a real environment, the image would be fetched from Azure Blob Storage.
        // The following commented code shows how it could be done with Azure SDK.
        // -----------------------------------------------------------------
        // /*
        // string connectionString = "<your-connection-string>";
        // string containerName = "<your-container-name>";
        // string blobName = "<your-blob-name>";
        // var blobClient = new BlobClient(connectionString, containerName, blobName);
        // using (var downloadStream = new MemoryStream())
        // {
        //     blobClient.DownloadTo(downloadStream);
        //     downloadStream.Position = 0;
        //     using (var fileStream = new FileStream(imagePath, FileMode.Create, FileAccess.Write))
        //     {
        //         downloadStream.CopyTo(fileStream);
        //     }
        // }
        // */

        // Verify that the image file exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            Cleanup(tempFolder);
            return;
        }

        // Read the barcode from the image using Aspose.BarCode
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            bool anyFound = false;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                anyFound = true;
                Console.WriteLine($"Barcode type: {result.CodeTypeName}");
                Console.WriteLine($"Barcode data: {result.CodeText}");
            }

            if (!anyFound)
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }

        // Clean up temporary files and folder
        Cleanup(tempFolder);
    }

    /// <summary>
    /// Deletes the specified folder and all its contents, handling any exceptions.
    /// </summary>
    /// <param name="folderPath">The path of the folder to delete.</param>
    static void Cleanup(string folderPath)
    {
        try
        {
            if (Directory.Exists(folderPath))
            {
                Directory.Delete(folderPath, true);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup failed: {ex.Message}");
        }
    }
}
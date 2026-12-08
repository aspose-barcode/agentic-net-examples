// Title: Generate Swiss Post Parcel International Barcode with Auto‑Corrected Checksum
// Description: Demonstrates creating a Swiss Post Parcel International barcode, letting Aspose.BarCode auto‑correct an invalid checksum, and saving the image to a temporary folder.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to produce a Swiss Post Parcel barcode and BarCodeReader to decode it. Developers working with postal symbologies often need to generate barcodes, validate data (including checksum correction), and read back the encoded information. The key API classes demonstrated are BarcodeGenerator, BarCodeReader, and related parameter objects, which are common in logistics, shipping, and inventory applications.
// Prompt: Generate a Swiss Post Parcel international barcode with checksum auto‑correction and store in a cloud storage bucket.
// Tags: swisspost, parcel, barcode, generation, recognition, checksum, png, aspose.barcode, cloud storage

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Swiss Post Parcel International barcode,
/// automatically corrects an invalid checksum, saves the image locally,
/// and demonstrates how to read the barcode back for verification.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, saving, and reading.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a unique temporary output directory for the barcode image.
        // ------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "SwissPostBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // ------------------------------------------------------------
        // Define a raw code with an intentionally incorrect checksum.
        // Aspose.BarCode will automatically correct the checksum during generation.
        // ------------------------------------------------------------
        string rawCode = "RM999605017CH";

        // ------------------------------------------------------------
        // Generate the Swiss Post Parcel International barcode and save it as PNG.
        // ------------------------------------------------------------
        string barcodePath = Path.Combine(outputDir, "SwissPostInternational.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, rawCode))
        {
            // Set visual parameters: module size and bar height.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode image.
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode image saved to: {barcodePath}");

        // ------------------------------------------------------------
        // Read back the saved barcode to verify that the checksum was auto‑corrected.
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.SwissPostParcel))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Detected type: {result.CodeTypeName}");
                Console.WriteLine($"Detected data: {result.CodeText}");
            }
        }

        // ------------------------------------------------------------
        // Cloud storage upload (placeholder)
        // In a real environment you would upload 'barcodePath' to a cloud bucket,
        // e.g., using Azure Blob Storage SDK, AWS S3 SDK, or Google Cloud Storage SDK.
        // The required SDKs are not available in the snippet runner, so this step
        // is represented as a comment.
        // ------------------------------------------------------------
        // Example (Azure Blob Storage):
        // var blobClient = new BlobClient(connectionString, containerName, "SwissPostInternational.png");
        // using (FileStream fs = File.OpenRead(barcodePath))
        // {
        //     blobClient.Upload(fs);
        // }

        // ------------------------------------------------------------
        // Optional cleanup of local files.
        // ------------------------------------------------------------
        // File.Delete(barcodePath);
        // Directory.Delete(outputDir, true);
    }
}
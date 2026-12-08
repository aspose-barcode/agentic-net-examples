// Title: Generate QR Code, store as BLOB, and display as Base64 image
// Description: Demonstrates creating a QR Code barcode, saving its image bytes as a BLOB (simulated with a file), retrieving it, converting to Base64 for web embedding, and decoding to verify the content.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for QR code creation, BarCodeReader for decoding, and handling of image data as binary BLOBs—common tasks when integrating barcodes into web applications or databases. Developers often need to store barcode images in databases, retrieve them, and render them on web pages, making this pattern a typical workflow.
// Prompt: Generate QR Code barcode and retrieve stored BLOB from database for display on web page.
// Tags: qr code, barcode generation, barcode recognition, blob storage, base64, aspose.barcode, image encoding

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR Code, simulates storing it as a BLOB,
/// retrieves it, converts it to a Base64 string for web display, and verifies
/// the QR content by decoding the image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the QR Code generation, BLOB handling,
    /// Base64 conversion, and decoding steps.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the QR code.
        string qrText = "https://example.com";

        // Generate QR code and capture the image bytes (simulating a BLOB column).
        byte[] barcodeBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            // Set visual appearance: black bars on white background.
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                barcodeBytes = ms.ToArray();
            }
        }

        // Simulate persisting the BLOB to a database by writing it to a temporary file.
        string blobPath = Path.Combine(Path.GetTempPath(), "qr_blob.bin");
        File.WriteAllBytes(blobPath, barcodeBytes);
        Console.WriteLine($"Barcode BLOB saved to: {blobPath}");

        // Simulate retrieving the BLOB from the database.
        if (!File.Exists(blobPath))
        {
            Console.WriteLine("Error: BLOB file not found.");
            return;
        }

        byte[] retrievedBytes = File.ReadAllBytes(blobPath);
        Console.WriteLine($"Retrieved BLOB size: {retrievedBytes.Length} bytes");

        // Convert the image bytes to a Base64 string for embedding in an HTML <img> tag.
        string base64Image = Convert.ToBase64String(retrievedBytes);
        Console.WriteLine("Base64 image data (for web page <img src=\"data:image/png;base64,...\">):");
        Console.WriteLine(base64Image);

        // Decode the QR code from the retrieved image bytes to verify correctness.
        using (var ms = new MemoryStream(retrievedBytes))
        {
            using (var reader = new BarCodeReader(ms, DecodeType.QR))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Decoded QR text: {result.CodeText}");
                }
            }
        }
    }
}
// Title: Retrieve and Decode Barcode BLOB from Database
// Description: Demonstrates generating a barcode, storing it as a byte array (simulating a database BLOB), retrieving it, and decoding to verify data integrity.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create a barcode image, store it as binary data, and then use BarCodeReader to decode the image from a stream. Developers working with barcode storage, database BLOB handling, or data validation can use these APIs to ensure that saved barcodes can be correctly read back.
// Prompt: Retrieve a stored barcode BLOB from the database and decode it to verify data integrity.
// Tags: barcode, code128, generation, recognition, blob, database, integrity, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, stores it as a byte array
/// (simulating a database BLOB), reads the BLOB back, decodes the barcode,
/// and verifies that the decoded text matches the original data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the generate‑store‑retrieve‑decode workflow.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Define original data and barcode symbology
        // --------------------------------------------------------------------
        string originalText = "1234567890";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // --------------------------------------------------------------------
        // 2. Generate barcode image and capture it as a byte array (BLOB)
        // --------------------------------------------------------------------
        byte[] barcodeBlob;
        using (var generator = new BarcodeGenerator(encodeType, originalText))
        {
            // Optional: fine‑tune image size by setting X‑dimension in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            using (var ms = new MemoryStream())
            {
                // Save the barcode to the memory stream in PNG format
                generator.Save(ms, BarCodeImageFormat.Png);
                // Convert the stream contents to a byte array for storage
                barcodeBlob = ms.ToArray();
            }
        }

        // --------------------------------------------------------------------
        // 3. Retrieve the stored BLOB (simulated) and decode the barcode
        // --------------------------------------------------------------------
        BaseDecodeType decodeType = DecodeType.Code128;
        string decodedText = null;

        using (var ms = new MemoryStream(barcodeBlob))
        {
            // Ensure the stream is positioned at the beginning before reading
            ms.Position = 0;

            using (var reader = new BarCodeReader(ms, decodeType))
            {
                // Read all barcodes found in the image (expecting a single result)
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results != null && results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
                {
                    decodedText = results[0].CodeText;
                }
            }
        }

        // --------------------------------------------------------------------
        // 4. Verify that the decoded text matches the original data
        // --------------------------------------------------------------------
        bool isValid = !string.IsNullOrEmpty(decodedText) && decodedText == originalText;

        Console.WriteLine(isValid
            ? $"Success: decoded text matches original ('{decodedText}')."
            : $"Failure: decoded text does not match. Original='{originalText}', Decoded='{decodedText ?? "null"}'.");

        // Note: In a real scenario, replace the in‑memory byte array with actual
        // database read/write operations using SqlConnection, SqlCommand, etc.
    }
}
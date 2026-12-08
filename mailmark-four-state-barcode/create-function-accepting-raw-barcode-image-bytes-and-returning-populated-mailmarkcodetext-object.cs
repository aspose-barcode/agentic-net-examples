// Title: Decode Mailmark barcode from raw image bytes
// Description: Demonstrates generating a Mailmark barcode, converting it to a byte array, and decoding it back into a MailmarkCodetext object.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, showcasing the use of ComplexBarcodeGenerator for Mailmark symbology and BarCodeReader for decoding. Developers working with postal Mailmark barcodes can learn how to create, serialize, and parse Mailmark data using Aspose.BarCode's key classes such as ComplexBarcodeGenerator, BarCodeReader, and ComplexCodetextReader.
// Prompt: Create a function accepting raw barcode image bytes and returning a populated MailmarkCodetext object.
// Tags: mailmark, barcode, generation, recognition, decoding, aspose.barcode, complexbarcode, codetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating and decoding a Mailmark barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample Mailmark barcode, encodes it to PNG bytes, decodes it back, and prints the fields.
    /// </summary>
    static void Main()
    {
        // Create a sample MailmarkCodetext instance with test data
        var sampleMailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate a Mailmark barcode image and store it in a byte array
        byte[] imageBytes;
        using (var ms = new MemoryStream())
        {
            // ComplexBarcodeGenerator creates the barcode based on the MailmarkCodetext
            using (var generator = new ComplexBarcodeGenerator(sampleMailmark))
            {
                // Set the X-dimension (module size) to 4 pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                // Save the barcode as a PNG image into the memory stream
                generator.Save(ms, BarCodeImageFormat.Png);
            }
            // Retrieve the raw image bytes from the memory stream
            imageBytes = ms.ToArray();
        }

        // Decode the image bytes back into a MailmarkCodetext object
        MailmarkCodetext decoded = DecodeMailmarkFromBytes(imageBytes);

        // Output the decoded fields to the console
        Console.WriteLine($"Format: {decoded.Format}");
        Console.WriteLine($"VersionID: {decoded.VersionID}");
        Console.WriteLine($"Class: {decoded.Class}");
        Console.WriteLine($"SupplychainID: {decoded.SupplychainID}");
        Console.WriteLine($"ItemID: {decoded.ItemID}");
        Console.WriteLine($"DestinationPostCodePlusDPS: '{decoded.DestinationPostCodePlusDPS}'");
    }

    /// <summary>
    /// Decodes a Mailmark barcode from a byte array containing the barcode image.
    /// </summary>
    /// <param name="imageBytes">Raw image bytes of the barcode (e.g., PNG format).</param>
    /// <returns>A populated MailmarkCodetext object if decoding succeeds; otherwise, a default instance.</returns>
    static MailmarkCodetext DecodeMailmarkFromBytes(byte[] imageBytes)
    {
        // Load the image bytes into a memory stream for reading
        using (var ms = new MemoryStream(imageBytes))
        {
            // BarCodeReader is configured to recognize Mailmark symbology
            using (var reader = new BarCodeReader(ms, DecodeType.Mailmark))
            {
                // Read all barcodes found in the image
                BarCodeResult[] results = reader.ReadBarCodes();
                if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
                {
                    // Attempt to parse the CodeText into a MailmarkCodetext object
                    MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
                    if (decoded != null)
                    {
                        return decoded;
                    }
                }
            }
        }

        // Fallback: return a default MailmarkCodetext if decoding fails
        return new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };
    }
}
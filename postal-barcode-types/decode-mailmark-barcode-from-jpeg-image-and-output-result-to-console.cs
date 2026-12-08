// Title: Decode Mailmark barcode from JPEG image
// Description: Demonstrates generating a Mailmark barcode, saving it as a JPEG, then decoding it and printing the parsed fields to the console.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on complex barcodes such as Mailmark. It shows how to use ComplexBarcodeGenerator to create a Mailmark barcode, BarCodeReader with DecodeType.Mailmark to read it, and ComplexCodetextReader to parse the codetext into its components. Developers working with postal or logistics solutions often need to generate and validate Mailmark symbols, making this pattern a common use case.
// Prompt: Decode a Mailmark barcode from a JPEG image and output the result to the console.
// Tags: mailmark, barcode, decoding, jpeg, console, aspose.barcode, complexbarcode, generation, recognition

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
    /// Entry point. Generates a Mailmark barcode image, reads it back, and prints decoded fields.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory to store the generated image
        string tempDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "mailmark.jpg");

        // Configure Mailmark codetext with required fields
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the Mailmark barcode and save it as a JPEG image
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Image file not found.");
            return;
        }

        // Read the barcode from the JPEG image using Mailmark decode type
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            var results = reader.ReadBarCodes();

            // Check if any barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                // Iterate through detected barcodes (normally only one)
                foreach (var result in results)
                {
                    // Attempt to parse the Mailmark codetext into its components
                    var decoded = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                    if (decoded != null)
                    {
                        // Output each component of the decoded Mailmark data
                        Console.WriteLine($"Format: {decoded.Format}");
                        Console.WriteLine($"VersionID: {decoded.VersionID}");
                        Console.WriteLine($"Class: {decoded.Class}");
                        Console.WriteLine($"SupplychainID: {decoded.SupplychainID}");
                        Console.WriteLine($"ItemID: {decoded.ItemID}");
                        Console.WriteLine($"DestinationPostCodePlusDPS: {decoded.DestinationPostCodePlusDPS}");
                    }
                    else
                    {
                        Console.WriteLine("Failed to parse Mailmark codetext.");
                    }
                }
            }
        }
    }
}
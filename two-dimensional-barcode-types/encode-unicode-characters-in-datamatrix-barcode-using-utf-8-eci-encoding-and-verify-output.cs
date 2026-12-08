// Title: Encode Unicode Text in DataMatrix Barcode with UTF‑8 ECI and Verify Decoding
// Description: Demonstrates how to generate a DataMatrix barcode containing Unicode characters using UTF‑8 ECI encoding, save it as PNG, and then read it back to verify the encoded text.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator with EncodeTypes.DataMatrix, configure DataMatrixEncodeMode.ECI and ECIEncodings.UTF8, and then employ BarCodeReader to decode the image. Developers working with international text, QR/DataMatrix symbologies, or needing ECI support will find these APIs essential for creating and validating barcodes across different languages.
// Prompt: Encode Unicode characters in DataMatrix barcode using UTF‑8 ECI encoding and verify the output.
// Tags: datamatrix,unicode,utf-8,eci,barcode generation,barcode recognition,aspose.barcode,csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a DataMatrix barcode with Unicode text using UTF‑8 ECI encoding,
/// saves it to a PNG file, and then reads the barcode back to verify the encoded content.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, saving, and verification.
    /// </summary>
    static void Main()
    {
        // Unicode text to encode in the barcode
        string unicodeText = "Aspose常に先を行";

        // Prepare a temporary directory and file path for the generated image
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "DataMatrix_UTF8_ECI.png");

        // Generate a DataMatrix barcode with UTF‑8 ECI encoding
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, unicodeText))
        {
            // Set the DataMatrix encoding mode to ECI and specify UTF‑8 as the ECI encoding
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI;
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the barcode image as PNG
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode from the saved image and compare the decoded text with the original
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            bool found = false;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                if (result.CodeText == unicodeText)
                {
                    Console.WriteLine("Verification succeeded: decoded text matches original.");
                }
                else
                {
                    Console.WriteLine("Verification failed: decoded text does not match original.");
                }
                found = true;
            }

            if (!found)
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}
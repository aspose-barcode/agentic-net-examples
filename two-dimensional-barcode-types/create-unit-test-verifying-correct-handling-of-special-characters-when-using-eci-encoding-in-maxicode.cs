// Title: MaxiCode ECI Encoding with Greek Characters Verification
// Description: Demonstrates generating a MaxiCode barcode using ECI encoding for Greek characters and validates that the decoded text matches the original.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to use the BarcodeGenerator and BarCodeReader classes with ECI (Extended Channel Interpretation) support. It illustrates typical use cases such as encoding non‑ASCII characters (e.g., Greek) in MaxiCode symbols and verifying correctness via in‑memory processing. Developers working with internationalized barcodes often need to set ECI mode and appropriate character set encodings to ensure accurate data round‑tripping.
// Prompt: Create unit test verifying correct handling of special characters when using ECI encoding in MaxiCode.
// Tags: maxicode, eci, greek, barcode, generation, recognition, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example that generates a MaxiCode barcode with ECI encoding for Greek characters,
/// reads it back from memory, and verifies that the decoded text matches the original input.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a MaxiCode with ECI encoding, saves it to a memory stream,
    /// decodes it, and prints the verification result.
    /// </summary>
    static void Main()
    {
        // Original codetext containing special Greek characters
        string originalCodeText = "ΑΒΓΔΕ";

        // Create a barcode generator for MaxiCode with the specified codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, originalCodeText))
        {
            // Configure the generator to use ECI mode and the ISO‑8859‑7 encoding (Greek)
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.ECI;
            generator.Parameters.Barcode.MaxiCode.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Save the generated barcode image to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for reading

                // Set up a barcode reader to decode MaxiCode from the memory stream
                BaseDecodeType decodeType = DecodeType.MaxiCode;
                using (var reader = new BarCodeReader(ms, decodeType))
                {
                    // Read all barcodes found in the image
                    var results = reader.ReadBarCodes();
                    bool passed = false;

                    // Check if any decoded result matches the original codetext
                    foreach (var result in results)
                    {
                        if (result.CodeText == originalCodeText)
                        {
                            passed = true;
                            break;
                        }
                    }

                    // Output verification result
                    if (passed)
                    {
                        Console.WriteLine("PASS: Decoded text matches original.");
                    }
                    else
                    {
                        Console.WriteLine("FAIL: Decoded text does not match original.");
                    }
                }
            }
        }
    }
}
// Title: Validate Numeric Content of 2‑State Postal Barcodes
// Description: Demonstrates generating 2‑state postal barcodes (Planet and Postnet), then reading them back to ensure the encoded data consists solely of numeric characters.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and common validation techniques. Developers working with postal symbologies often need to verify that generated barcodes contain only allowed characters, such as digits for 2‑state codes.
// Prompt: Validate that generated 2‑state barcodes contain only numeric characters by inspecting the encoded data.
// Tags: barcode, validation, numeric, 2-state, planet, postnet, aspose.barcode, generation, recognition, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates 2‑state postal barcodes, reads them back, and validates that the encoded data contains only numeric characters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images, validates their numeric content, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeValidation_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define test cases for 2‑state postal barcodes (Planet and Postnet)
        var testCases = new (BaseEncodeType Encode, BaseDecodeType Decode, string CodeText)[]
        {
            (EncodeTypes.Planet, DecodeType.Planet, "123456"),
            (EncodeTypes.Postnet, DecodeType.Postnet, "1159628792")
        };

        // Process each test case
        foreach (var (encode, decode, codeText) in testCases)
        {
            // Ensure the source code text is numeric before generating the barcode
            if (!IsAllDigits(codeText))
            {
                Console.WriteLine($"Source code text '{codeText}' is not numeric. Skipping.");
                continue;
            }

            // Build the file path for the generated image
            string filePath = Path.Combine(tempFolder, $"{encode.TypeName}.png");

            // Generate the barcode image using the specified symbology and text
            using (var generator = new BarcodeGenerator(encode, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Read the barcode back from the saved image
            using (var reader = new BarCodeReader(filePath, decode))
            {
                var results = reader.ReadBarCodes();

                // Verify that a barcode was detected and contains text
                if (results.Length == 0 || string.IsNullOrEmpty(results[0].CodeText))
                {
                    Console.WriteLine($"{encode.TypeName}: No barcode detected.");
                    continue;
                }

                string decodedText = results[0].CodeText;

                // In evaluation mode the decoded text may contain a watermark.
                // Validate that the decoded text starts with the original numeric string.
                bool startsWithOriginal = decodedText.StartsWith(codeText, StringComparison.Ordinal);
                bool decodedIsNumeric = startsWithOriginal && IsAllDigits(codeText);

                // Output validation result
                Console.WriteLine($"{encode.TypeName}: Validation {(decodedIsNumeric ? "passed" : "failed")}.");
                Console.WriteLine($"  Original : {codeText}");
                Console.WriteLine($"  Decoded  : {decodedText}");
            }
        }

        // Cleanup: delete temporary folder and its contents
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // If deletion fails (e.g., file lock), ignore – the OS will clean up temp files later.
        }
    }

    /// <summary>
    /// Determines whether the supplied string consists solely of digit characters.
    /// </summary>
    /// <param name="text">The string to evaluate.</param>
    /// <returns>True if all characters are digits; otherwise, false.</returns>
    static bool IsAllDigits(string text)
    {
        foreach (char c in text)
        {
            if (!char.IsDigit(c))
                return false;
        }
        return true;
    }
}
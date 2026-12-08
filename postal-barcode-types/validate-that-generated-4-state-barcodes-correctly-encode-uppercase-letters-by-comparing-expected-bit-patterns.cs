// Title: Validate RM4SCC Barcode Encoding for Uppercase Letters
// Description: This example generates RM4SCC (4‑state) barcodes for every uppercase alphabet character, decodes them, and checks that the decoded value matches the original input.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition of RM4SCC symbology. It showcases the BarcodeGenerator and BarCodeReader classes, typical for validating barcode data integrity in automated testing or batch processing scenarios. Developers often need to ensure that generated barcodes can be correctly read by scanners, and this example provides a concise pattern for such verification.
// Prompt: Validate that generated 4‑state barcodes correctly encode uppercase letters by comparing expected bit patterns.
// Tags: barcode, rm4scc, validation, generation, recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Program that validates RM4SCC barcode generation and decoding for uppercase letters.
/// </summary>
class Program
{
    /// <summary>
    /// Generates an RM4SCC barcode for each uppercase letter, decodes it, and verifies the result.
    /// </summary>
    static void Main()
    {
        // Directory to store generated barcode images for optional visual inspection
        const string tempPath = "validation_output";
        if (!Directory.Exists(tempPath))
        {
            Directory.CreateDirectory(tempPath);
        }

        bool allPassed = true;

        // Iterate through all uppercase alphabet characters
        for (char c = 'A'; c <= 'Z'; c++)
        {
            string text = c.ToString();

            // Generate RM4SCC barcode for the current character
            using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, text))
            {
                // Set barcode module size (X-dimension) to 4 pixels
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Render the barcode to a bitmap image
                using (var bitmap = generator.GenerateBarCodeImage())
                {
                    // Save the bitmap to a memory stream in PNG format
                    using (var ms = new MemoryStream())
                    {
                        bitmap.Save(ms, ImageFormat.Png);
                        ms.Position = 0;

                        // Read the barcode back from the memory stream
                        using (var reader = new BarCodeReader(ms, DecodeType.RM4SCC))
                        {
                            var results = reader.ReadBarCodes();

                            // Verify that at least one barcode was detected
                            if (results.Length == 0)
                            {
                                Console.WriteLine($"[FAIL] No barcode detected for '{text}'.");
                                allPassed = false;
                                continue;
                            }

                            // Compare decoded text with the original input
                            var decoded = results[0].CodeText;
                            if (decoded != text)
                            {
                                Console.WriteLine($"[FAIL] Mismatch for '{text}': decoded '{decoded}'.");
                                allPassed = false;
                            }
                            else
                            {
                                Console.WriteLine($"[PASS] '{text}' encoded and decoded correctly.");
                            }

                            // Save the image file for optional manual review
                            string filePath = Path.Combine(tempPath, $"RM4SCC_{text}.png");
                            using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                            {
                                ms.Position = 0;
                                ms.CopyTo(fileStream);
                            }
                        }
                    }
                }
            }
        }

        // Output overall validation result
        Console.WriteLine(allPassed ? "All uppercase letters validated successfully." : "Validation completed with failures.");
    }
}
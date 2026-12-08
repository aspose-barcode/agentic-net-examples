// Title: Verify Swiss Post barcode generation and decoding
// Description: Demonstrates generating Swiss Post barcodes, saving them to memory, and decoding to confirm the routing and service codes match the original input.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator with EncodeTypes.SwissPostParcel and BarCodeReader with DecodeType.SwissPostParcel to create and validate barcodes. Developers often need to ensure that generated barcodes encode exact routing or service codes for postal applications, and this pattern illustrates typical usage of the API for unit‑test style verification.
// Prompt: Write unit tests that verify generated barcodes contain the exact routing and service code values.
// Tags: swisspost, barcode, generation, recognition, unit-test, aspnet, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates Swiss Post barcodes, decodes them, and reports pass/fail results.
/// </summary>
class Program
{
    /// <summary>
    /// Simple data holder for a test case containing the barcode text and a description.
    /// </summary>
    class TestCase
    {
        public string CodeText { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// Entry point that runs a series of barcode generation/recognition tests and prints a summary.
    /// </summary>
    static void Main()
    {
        // Define test cases with expected barcode values and human‑readable descriptions.
        var tests = new List<TestCase>
        {
            new TestCase { CodeText = "RM999605013CH", Description = "Swiss Post International Mail" },
            new TestCase { CodeText = "98.34.123456.12345678", Description = "Swiss Post Domestic Mail" },
            new TestCase { CodeText = "0327", Description = "Swiss Post Additional Service Code" }
        };

        int passed = 0;
        int failed = 0;

        // Execute each test and tally results.
        foreach (var test in tests)
        {
            bool result = RunTest(test);
            if (result)
            {
                passed++;
                Console.WriteLine($"PASS: {test.Description}");
            }
            else
            {
                failed++;
                Console.WriteLine($"FAIL: {test.Description}");
            }
        }

        // Output a concise summary of the test run.
        Console.WriteLine($"Test Summary: {passed} passed, {failed} failed.");
    }

    /// <summary>
    /// Generates a barcode for the given test case, decodes it, and verifies the decoded text matches the original.
    /// </summary>
    /// <param name="test">The test case containing the expected barcode text.</param>
    /// <returns>True if the decoded text matches; otherwise, false.</returns>
    static bool RunTest(TestCase test)
    {
        try
        {
            // Create a barcode generator for Swiss Post Parcel symbology with the specified code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, test.CodeText))
            {
                // Configure visual parameters.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;

                // Save the generated barcode to a memory stream in PNG format.
                using (var ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                    ms.Position = 0; // Reset stream position for reading.

                    // Decode the barcode from the memory stream.
                    using (var reader = new BarCodeReader(ms, DecodeType.SwissPostParcel))
                    {
                        var results = reader.ReadBarCodes();
                        if (results.Length == 0)
                        {
                            Console.WriteLine("No barcode detected.");
                            return false;
                        }

                        // Compare the decoded text with the expected value.
                        var decodedText = results[0].CodeText;
                        return string.Equals(decodedText, test.CodeText, StringComparison.Ordinal);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any unexpected exceptions and mark the test as failed.
            Console.WriteLine($"Exception during test '{test.Description}': {ex.Message}");
            return false;
        }
    }
}
// Title: Unit test for handling null or empty CodeText across all barcode symbologies
// Description: Demonstrates how to verify that Aspose.BarCode throws exceptions when CodeText is null or empty for every supported barcode type.
// Category-Description: This example belongs to the Aspose.BarCode generation validation category. It shows how to enumerate all EncodeTypes, create BarcodeGenerator instances, and enforce ThrowExceptionWhenCodeTextIncorrect to test error handling. Developers often need such unit‑style checks to ensure input validation for barcode symbologies like QR, Code128, DataMatrix, etc., using the BarcodeGenerator and related parameter classes.
// Prompt: Create unit test that verifies correct handling of null or empty CodeText for all barcode types.
// Tags: barcode symbology, validation, null handling, unit test, aspose.barcode, encode types, exception handling

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Contains the entry point that runs a simple validation suite checking that
/// Aspose.BarCode throws exceptions for null or empty CodeText across all supported symbologies.
/// </summary>
class Program
{
    /// <summary>
    /// Executes the validation tests and reports pass/fail statistics to the console.
    /// </summary>
    static void Main()
    {
        // Collect failure messages for any symbology that does not behave as expected
        List<string> failures = new List<string>();
        int totalTests = 0;

        // Retrieve all public static fields of EncodeTypes that are of type BaseEncodeType
        FieldInfo[] fields = typeof(EncodeTypes).GetFields(BindingFlags.Public | BindingFlags.Static);
        foreach (FieldInfo field in fields)
        {
            if (field.FieldType != typeof(BaseEncodeType))
                continue; // Skip non‑symbology fields

            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
            string symbologyName = field.Name;

            // ------------------------------------------------------------
            // Test case 1: Empty string as CodeText
            // ------------------------------------------------------------
            totalTests++;
            try
            {
                // Initialise generator with empty CodeText
                using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, ""))
                {
                    // Enable strict validation – an exception should be thrown for empty text
                    generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;

                    // Attempt to generate the barcode image; if no exception, record failure
                    using (Bitmap bmp = generator.GenerateBarCodeImage())
                    {
                        failures.Add($"{symbologyName} - Empty string did not throw.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Expected outcome: an exception is thrown
                Console.WriteLine($"{symbologyName} - Empty string exception: {ex.Message}");
            }

            // ------------------------------------------------------------
            // Test case 2: Null string as CodeText (set via SetCodeText)
            // ------------------------------------------------------------
            totalTests++;
            try
            {
                // Start with a valid dummy text, then attempt to set null
                using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, "DUMMY"))
                {
                    generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;

                    // This call should raise an ArgumentNullException or similar
                    generator.SetCodeText(null, Encoding.UTF8);

                    // If SetCodeText accepts null, attempt generation and record failure
                    using (Bitmap bmp = generator.GenerateBarCodeImage())
                    {
                        failures.Add($"{symbologyName} - Null string did not throw.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Expected outcome: an exception is thrown
                Console.WriteLine($"{symbologyName} - Null string exception: {ex.Message}");
            }
        }

        // ------------------------------------------------------------
        // Summary output
        // ------------------------------------------------------------
        Console.WriteLine();
        Console.WriteLine($"Total tests executed: {totalTests}");
        Console.WriteLine($"Passed: {totalTests - failures.Count}");
        Console.WriteLine($"Failed: {failures.Count}");

        if (failures.Count > 0)
        {
            Console.WriteLine("Failure details:");
            foreach (string f in failures)
            {
                Console.WriteLine(f);
            }
        }
        else
        {
            Console.WriteLine("All tests passed.");
        }
    }
}
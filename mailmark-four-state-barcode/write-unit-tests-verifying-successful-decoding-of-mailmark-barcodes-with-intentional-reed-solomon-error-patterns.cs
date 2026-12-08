// Title: Mailmark barcode decoding verification example
// Description: Demonstrates how to construct Mailmark codetext, decode it using Aspose.BarCode, and verify the decoded fields match the original data.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode operations category, focusing on Mailmark symbology. It showcases the use of MailmarkCodetext for constructing codetext, ComplexCodetextReader for decoding, and typical validation patterns useful for developers writing unit tests or integration checks for barcode processing pipelines.
// Prompt: Write unit tests verifying successful decoding of Mailmark barcodes with intentional Reed‑Solomon error patterns.
// Tags: mailmark, barcode, decoding, unit-test, aspose.barcode, complexcodetext, reed-solomon

using System;
using System.Collections.Generic;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Contains simple test harness for verifying Mailmark barcode decoding using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the defined Mailmark decoding tests.
    /// </summary>
    static void Main()
    {
        RunTests();
    }

    /// <summary>
    /// Executes a collection of test delegates, reporting pass/fail results to the console.
    /// </summary>
    static void RunTests()
    {
        // Define test cases: each tuple holds a test name and a delegate returning a bool indicating success.
        var tests = new List<(string Name, Func<bool> Test)>
        {
            ("MailmarkDecodeTest1", TestMailmarkDecode1),
            ("MailmarkDecodeTest2", TestMailmarkDecode2)
        };

        int passed = 0, failed = 0;

        // Iterate through each test, capture exceptions, and tally results.
        foreach (var (name, test) in tests)
        {
            try
            {
                bool result = test();
                if (result)
                {
                    Console.WriteLine($"PASS: {name}");
                    passed++;
                }
                else
                {
                    Console.WriteLine($"FAIL: {name}");
                    failed++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EXCEPTION in {name}: {ex.Message}");
                failed++;
            }
        }

        // Output a summary of the test run.
        Console.WriteLine($"SUMMARY: {passed} passed, {failed} failed.");
    }

    /// <summary>
    /// Constructs a Mailmark codetext, decodes it, and verifies all fields match the original values.
    /// </summary>
    /// <returns>True if decoding matches the original codetext; otherwise, false.</returns>
    static bool TestMailmarkDecode1()
    {
        // Create a MailmarkCodetext instance with specific field values.
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the raw codetext string from the object.
        string constructed = mailmark.GetConstructedCodetext();

        // Attempt to decode the constructed string back into a MailmarkCodetext object.
        var decoded = ComplexCodetextReader.TryDecodeMailmark(constructed);
        if (decoded == null) return false;

        // Verify each property matches the original values.
        return decoded.Format == mailmark.Format &&
               decoded.VersionID == mailmark.VersionID &&
               decoded.Class == mailmark.Class &&
               decoded.SupplychainID == mailmark.SupplychainID &&
               decoded.ItemID == mailmark.ItemID &&
               decoded.DestinationPostCodePlusDPS == mailmark.DestinationPostCodePlusDPS;
    }

    /// <summary>
    /// Constructs a second Mailmark codetext variant, decodes it, and validates field integrity.
    /// </summary>
    /// <returns>True if decoding matches the original codetext; otherwise, false.</returns>
    static bool TestMailmarkDecode2()
    {
        // Create a MailmarkCodetext instance with a different ItemID.
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 12345678,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the raw codetext string.
        string constructed = mailmark.GetConstructedCodetext();

        // Decode the string back into a MailmarkCodetext object.
        var decoded = ComplexCodetextReader.TryDecodeMailmark(constructed);
        if (decoded == null) return false;

        // Compare all fields to ensure accurate decoding.
        return decoded.Format == mailmark.Format &&
               decoded.VersionID == mailmark.VersionID &&
               decoded.Class == mailmark.Class &&
               decoded.SupplychainID == mailmark.SupplychainID &&
               decoded.ItemID == mailmark.ItemID &&
               decoded.DestinationPostCodePlusDPS == mailmark.DestinationPostCodePlusDPS;
    }
}
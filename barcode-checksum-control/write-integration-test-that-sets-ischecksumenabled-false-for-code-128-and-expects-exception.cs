// Title: Integration test for disabling checksum on Code 128 barcode
// Description: Demonstrates how disabling the checksum for a Code 128 barcode triggers an exception, useful for validating API constraints.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating barcode parameter validation. It uses BarcodeGenerator, EncodeTypes, and barcode parameters such as IsChecksumEnabled. Developers often need to ensure that unsupported configurations raise appropriate errors, especially when writing integration tests for barcode generation workflows.
// Prompt: Write an integration test that sets IsChecksumEnabled false for Code 128 and expects an exception.
// Tags: barcode, code128, checksum, integration-test, exception, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates an integration test that verifies disabling checksum for Code 128 throws an exception.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that runs the test and reports the result.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define temporary output file path for the generated barcode image
        string outputPath = Path.Combine(Path.GetTempPath(), "code128_test.png");
        bool exceptionThrown = false;

        try
        {
            // Create a barcode generator for Code128 with sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
            {
                // Attempt to disable checksum for Code128 (expected to throw)
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;

                // Save the barcode image (this line should not be reached)
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }
        catch (Exception ex)
        {
            // Capture the expected exception
            exceptionThrown = true;
            Console.WriteLine("Expected exception caught: " + ex.Message);
        }

        // Verify that the exception was thrown and report test outcome
        if (!exceptionThrown)
        {
            Console.WriteLine("Test failed: no exception was thrown when disabling checksum for Code128.");
        }
        else
        {
            Console.WriteLine("Test passed.");
        }
    }
}
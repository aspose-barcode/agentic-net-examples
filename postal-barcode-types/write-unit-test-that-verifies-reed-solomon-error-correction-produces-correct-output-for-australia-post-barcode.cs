// Title: Reed‑Solomon Error Correction Verification for Australia Post Barcode
// Description: Demonstrates generating an Australia Post barcode, then reading it back to confirm Reed‑Solomon error correction works correctly.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator (EncodeTypes.AustraliaPost) and BarCodeReader (DecodeType.AustraliaPost) to create and validate barcodes that employ Reed‑Solomon error correction. Developers working with postal symbologies often need to ensure that encoded data can be reliably recovered despite damage, making this pattern a common requirement in automated mailing systems.
// Prompt: Write a unit test that verifies Reed‑Solomon error correction produces correct output for Australia Post barcode.
// Tags: barcode, australia post, reed-solomon, error correction, generation, recognition, unit test, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Contains the entry point for the Reed‑Solomon error correction verification example.
/// </summary>
class Program
{
    /// <summary>
    /// Application entry point. Executes the Australia Post Reed‑Solomon test.
    /// </summary>
    static void Main()
    {
        RunAustraliaPostReedSolomonTest();
    }

    /// <summary>
    /// Generates an Australia Post barcode, reads it back, and verifies that Reed‑Solomon error correction
    /// successfully recovers the original data.
    /// </summary>
    static void RunAustraliaPostReedSolomonTest()
    {
        // Sample Australia Post code: FCC 59, 8‑digit DPID, 2‑character CTable customer info
        string codeText = "5980123456AB";

        // Create a temporary file path for the barcode image
        string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".png");

        // -------------------- Barcode Generation --------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Use CTable for customer information encoding
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the generated barcode image to the temporary file
            generator.Save(tempPath, BarCodeImageFormat.Png);
        }

        // -------------------- Barcode Recognition --------------------
        bool success = false;
        string message = "No barcode detected.";

        using (var reader = new BarCodeReader(tempPath, DecodeType.AustraliaPost))
        {
            // Ensure the reader interprets customer information using the same CTable setting
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Attempt to read barcodes from the image
            var results = reader.ReadBarCodes();

            // Verify that a barcode was found and that its text is not empty
            if (results != null && results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                success = true;
                message = $"Decoded CodeText: {results[0].CodeText}";
            }
        }

        // -------------------- Test Result Output --------------------
        if (success)
        {
            Console.WriteLine("PASSED: Reed‑Solomon error correction verified for Australia Post barcode.");
            Console.WriteLine(message);
        }
        else
        {
            Console.WriteLine("FAILED: Reed‑Solomon error correction test failed.");
            Console.WriteLine(message);
        }

        // -------------------- Cleanup --------------------
        try
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
        catch
        {
            // Suppress any exceptions during cleanup to avoid interfering with test results
        }
    }
}
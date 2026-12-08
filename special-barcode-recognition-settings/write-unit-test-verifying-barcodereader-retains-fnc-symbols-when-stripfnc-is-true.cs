// Title: BarCodeReader StripFNC behavior verification
// Description: Demonstrates reading a Code128 barcode containing FNC symbols and verifies that the StripFNC setting controls whether those symbols are retained in the decoded text.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create a barcode with special Function (FNC) characters and BarCodeReader to decode it while toggling the StripFNC option. Developers working with barcode symbologies that embed control characters (e.g., Code128, GS1) often need to preserve or remove these symbols during scanning; this snippet illustrates the typical API workflow for such scenarios.
// Prompt: Write a unit test verifying BarCodeReader retains FNC symbols when StripFNC is true.
// Tags: barcode, code128, fnc, stripfnc, generation, recognition, unit-test, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Code128 barcode containing FNC symbols,
/// read it with different StripFNC settings, and evaluate the results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with StripFNC
    /// enabled and disabled, and prints the verification outcome.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a temporary folder for the barcode image
        // ------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "FncTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "code128_fnc.png");

        // ------------------------------------------------------------
        // Create a Code128 barcode that includes FNC1, FNC2, and FNC3 symbols
        // ------------------------------------------------------------
        string fnc1 = ((char)241).ToString(); // FNC1
        string fnc2 = ((char)242).ToString(); // FNC2
        string fnc3 = ((char)243).ToString(); // FNC3
        string codeText = "Aspose" + fnc1 + fnc2 + fnc3;

        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Use a small X-dimension for a compact image
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read the barcode with StripFNC = false (FNC symbols should be retained)
        // ------------------------------------------------------------
        bool retainFnc = false;
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = false;
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0)
            {
                string decoded = results[0].CodeText;
                retainFnc = decoded.Contains("<FNC1>") && decoded.Contains("<FNC2>") && decoded.Contains("<FNC3>");
                Console.WriteLine("StripFNC = false, CodeText: " + decoded);
            }
        }

        // ------------------------------------------------------------
        // Read the barcode with StripFNC = true (FNC symbols should be stripped)
        // ------------------------------------------------------------
        bool stripFnc = false;
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true;
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0)
            {
                string decoded = results[0].CodeText;
                stripFnc = !decoded.Contains("<FNC1>") && !decoded.Contains("<FNC2>") && !decoded.Contains("<FNC3>");
                Console.WriteLine("StripFNC = true, CodeText: " + decoded);
            }
        }

        // ------------------------------------------------------------
        // Evaluate and output the test result
        // ------------------------------------------------------------
        if (retainFnc && stripFnc)
        {
            Console.WriteLine("TEST PASSED: FNC symbols retained when StripFNC is false and stripped when true.");
        }
        else
        {
            Console.WriteLine("TEST FAILED:");
            if (!retainFnc) Console.WriteLine("- FNC symbols were not retained with StripFNC = false.");
            if (!stripFnc) Console.WriteLine("- FNC symbols were not stripped with StripFNC = true.");
        }

        // ------------------------------------------------------------
        // Cleanup temporary files and folder
        // ------------------------------------------------------------
        try
        {
            if (File.Exists(imagePath)) File.Delete(imagePath);
            if (Directory.Exists(tempFolder)) Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}
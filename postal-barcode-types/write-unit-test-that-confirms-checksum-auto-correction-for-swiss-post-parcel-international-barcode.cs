// Title: Checksum Auto‑Correction Test for Swiss Post Parcel Barcode
// Description: Demonstrates how to generate a Swiss Post Parcel barcode with an incorrect checksum, then reads it back to verify that Aspose.BarCode automatically corrects the checksum.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on error‑handling and checksum validation. It uses BarcodeGenerator, BarCodeReader, and related parameter classes to illustrate typical scenarios where developers need to ensure data integrity for postal symbologies such as SwissPostParcel. The snippet shows how to create a barcode, decode it, and confirm auto‑correction, a common requirement in shipping and logistics applications.
// Prompt: Write a unit test that confirms checksum auto‑correction for Swiss Post Parcel international barcode.
// Tags: barcode, swisspostparcel, checksum, auto-correction, generation, recognition, unit-test, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that verifies checksum auto‑correction for the Swiss Post Parcel barcode.
/// It generates a barcode with an intentionally wrong checksum, reads it back, and checks
/// whether the library corrects the value automatically.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, recognition, validation, and cleanup.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder to store the generated barcode image.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "SwissPostTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "SwissPostInternationalWrong.png");

        // Expected corrected barcode text after auto‑correction.
        const string expectedCorrectCode = "RM999605013CH";

        // --------------------------------------------------------------------
        // Generate a Swiss Post Parcel barcode with an incorrect checksum.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "RM999605017CH"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Read the barcode from the image and capture the decoded text.
        // --------------------------------------------------------------------
        string readCode = null;
        using (var reader = new BarCodeReader(imagePath, DecodeType.SwissPostParcel))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                readCode = result.CodeText;
                break; // Only need the first result.
            }
        }

        // --------------------------------------------------------------------
        // Verify whether the decoded text matches the expected corrected value.
        // --------------------------------------------------------------------
        if (readCode == null)
        {
            Console.WriteLine("FAILED: No barcode detected.");
        }
        else if (readCode == expectedCorrectCode)
        {
            Console.WriteLine("PASSED: Checksum auto‑correction verified.");
        }
        else
        {
            Console.WriteLine($"FAILED: Expected '{expectedCorrectCode}', but got '{readCode}'.");
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories.
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors.
        }
    }
}
// Title: Toggle Codetext Visibility in PDF417 Barcode
// Description: Demonstrates how to generate PDF417 barcodes with visible and hidden codetext by adjusting CodeTextParameters.Location.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on codetext display control. It uses BarcodeGenerator, EncodeTypes, and CodeTextParameters to show or hide the human‑readable text. Developers often need to toggle codetext visibility for UI design, printing constraints, or data privacy, making this pattern a common requirement in barcode rendering scenarios.
// Prompt: Write unit tests that verify toggling CodetextParameters.Visible correctly shows and hides the main barcode text.
// Tags: pdf417, codetext, visibility, barcode, generation, aspose.barcode, unit-test

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Contains a simple test that verifies barcode codetext visibility toggling.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Executes the codetext visibility test and reports the result.
    /// </summary>
    static void Main()
    {
        try
        {
            // Run the visibility test
            TestCodetextVisibility();
            Console.WriteLine("All tests passed.");
        }
        catch (Exception ex)
        {
            // Report any failure
            Console.WriteLine($"Test failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates two PDF417 barcodes—one with visible codetext and one with hidden codetext—then validates the output files.
    /// </summary>
    static void TestCodetextVisibility()
    {
        // Create a unique temporary directory for test artifacts
        string tempDir = Path.Combine(Path.GetTempPath(), "CodetextTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Paths for the generated images
        string visiblePath = Path.Combine(tempDir, "visible.png");
        string hiddenPath = Path.Combine(tempDir, "hidden.png");

        // Generate barcode with visible codetext (default location is Below)
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleText"))
        {
            generator.Parameters.Barcode.Pdf417.Rows = 12;
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;
            generator.Save(visiblePath, BarCodeImageFormat.Png);
        }

        // Generate barcode with hidden codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleText"))
        {
            generator.Parameters.Barcode.Pdf417.Rows = 12;
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            generator.Save(hiddenPath, BarCodeImageFormat.Png);
        }

        // Verify both files were created
        if (!File.Exists(visiblePath) || !File.Exists(hiddenPath))
            throw new Exception("One or both barcode images were not created.");

        // Simple verification: hidden text image should not be larger than visible text image
        long sizeVisible = new FileInfo(visiblePath).Length;
        long sizeHidden = new FileInfo(hiddenPath).Length;
        if (sizeHidden >= sizeVisible)
            throw new Exception("Hidden codetext image is not smaller than the visible codetext image.");

        // Clean up temporary files and directory
        Directory.Delete(tempDir, true);
    }
}
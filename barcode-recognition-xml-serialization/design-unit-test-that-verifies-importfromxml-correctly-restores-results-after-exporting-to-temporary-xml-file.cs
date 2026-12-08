// Title: Unit Test for ImportFromXml Restores Barcode Generation Settings
// Description: Demonstrates exporting a BarcodeGenerator to XML, importing it back, and verifying that the regenerated image matches the original.
// Category-Description: Shows Aspose.BarCode XML serialization and deserialization, using BarcodeGenerator, ExportToXml, ImportFromXml, and image comparison. Typical for developers who need to persist barcode settings, perform round‑trip tests, or integrate barcode generation into CI pipelines.
// Prompt: Design a unit test that verifies ImportFromXml correctly restores results after exporting to a temporary XML file.
// Tags: barcode, xml, import, export, unit-test, aspose.barcode, qr, image-comparison

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that validates the round‑trip XML serialization of <see cref="BarcodeGenerator"/>.
/// </summary>
class Program
{
    /// <summary>
    /// Executes the test: generates a QR code, exports settings to XML, re‑imports, and compares the resulting images.
    /// </summary>
    static void Main()
    {
        // ---------- Prepare temporary working directory and file paths ----------
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string xmlPath = Path.Combine(tempDir, "generator.xml");
        string originalImagePath = Path.Combine(tempDir, "original.png");
        string loadedImagePath = Path.Combine(tempDir, "loaded.png");

        // ---------- Create original barcode generator, configure it, export to XML, and save image ----------
        using (var originalGen = new BarcodeGenerator(EncodeTypes.QR, "TestCode"))
        {
            originalGen.Parameters.Barcode.XDimension.Pixels = 4;
            originalGen.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            originalGen.ExportToXml(xmlPath);
            originalGen.Save(originalImagePath, BarCodeImageFormat.Png);
        }

        // ---------- Import generator from the previously saved XML and generate a second image ----------
        BarcodeGenerator loadedGen = BarcodeGenerator.ImportFromXml(xmlPath);
        loadedGen.Save(loadedImagePath, BarCodeImageFormat.Png);

        // ---------- Compare the two generated images pixel by pixel ----------
        bool imagesEqual = false;
        using (var bmpOriginal = new Bitmap(originalImagePath))
        using (var bmpLoaded = new Bitmap(loadedImagePath))
        {
            imagesEqual = CompareBitmaps(bmpOriginal, bmpLoaded);
        }

        // ---------- Output the test result ----------
        if (imagesEqual)
        {
            Console.WriteLine("Test Passed: Imported generator produces identical image.");
        }
        else
        {
            Console.WriteLine("Test Failed: Images differ after import.");
        }

        // ---------- Clean up temporary files and directory ----------
        try
        {
            if (File.Exists(xmlPath)) File.Delete(xmlPath);
            if (File.Exists(originalImagePath)) File.Delete(originalImagePath);
            if (File.Exists(loadedImagePath)) File.Delete(loadedImagePath);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect test result
        }
    }

    /// <summary>
    /// Compares two <see cref="Bitmap"/> objects for exact pixel equality.
    /// </summary>
    /// <param name="bmp1">First bitmap.</param>
    /// <param name="bmp2">Second bitmap.</param>
    /// <returns>True if both bitmaps have identical dimensions and pixel data; otherwise, false.</returns>
    static bool CompareBitmaps(Bitmap bmp1, Bitmap bmp2)
    {
        if (bmp1.Width != bmp2.Width || bmp1.Height != bmp2.Height)
            return false;

        for (int y = 0; y < bmp1.Height; y++)
        {
            for (int x = 0; x < bmp1.Width; x++)
            {
                if (!bmp1.GetPixel(x, y).Equals(bmp2.GetPixel(x, y)))
                    return false;
            }
        }
        return true;
    }
}
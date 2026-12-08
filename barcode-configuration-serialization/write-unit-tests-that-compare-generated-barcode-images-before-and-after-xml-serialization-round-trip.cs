// Title: Barcode XML Serialization Round‑Trip Validation
// Description: Demonstrates generating a QR barcode, exporting its generator state to XML, re‑importing the state, and verifying that the regenerated image matches the original.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator for QR code creation, state persistence via ExportToXml/ImportFromXml, and image comparison. This example belongs to the Aspose.BarCode generation and serialization category, where developers need to store and restore barcode settings across sessions or services. Typical use cases include persisting barcode configurations, automated testing, and ensuring consistent output after serialization.
// Prompt: Write unit tests that compare generated barcode images before and after XML serialization round‑trip.
// Tags: qr,barcode,serialization,xml,comparison,image,aspose.barcode,generation,unit-test

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that validates barcode image consistency after XML serialization round‑trip.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode, saves its state to XML, reloads it,
    /// regenerates the barcode, and compares the two images byte‑by‑byte.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for test artifacts
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string xmlPath = Path.Combine(tempDir, "generator_state.xml");

        // Generate the original barcode and capture its image bytes
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Test123"))
        {
            // Optional: adjust barcode appearance
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            byte[] originalImageBytes;
            using (var bitmap = generator.GenerateBarCodeImage())
            {
                using (var ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Png);
                    originalImageBytes = ms.ToArray();
                }
            }

            // Export the generator's configuration to an XML file
            generator.ExportToXml(xmlPath);

            // Import the configuration from XML and generate a new barcode image
            using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
            {
                byte[] importedImageBytes;
                using (var bitmap = importedGenerator.GenerateBarCodeImage())
                {
                    using (var ms = new MemoryStream())
                    {
                        bitmap.Save(ms, ImageFormat.Png);
                        importedImageBytes = ms.ToArray();
                    }
                }

                // Compare the two images byte by byte
                bool imagesIdentical = originalImageBytes.Length == importedImageBytes.Length;
                if (imagesIdentical)
                {
                    for (int i = 0; i < originalImageBytes.Length; i++)
                    {
                        if (originalImageBytes[i] != importedImageBytes[i])
                        {
                            imagesIdentical = false;
                            break;
                        }
                    }
                }

                Console.WriteLine(imagesIdentical
                    ? "PASS: Barcode images are identical after XML round‑trip."
                    : "FAIL: Barcode images differ after XML round‑trip.");
            }
        }

        // Clean up temporary files and directory
        try
        {
            if (File.Exists(xmlPath))
                File.Delete(xmlPath);
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect test result
        }
    }
}
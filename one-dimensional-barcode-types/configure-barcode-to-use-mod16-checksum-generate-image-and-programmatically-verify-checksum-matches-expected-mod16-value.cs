// Title: Codabar barcode generation with Mod16 checksum and verification
// Description: Demonstrates generating a Codabar barcode using the Mod16 checksum algorithm, saving it as a PNG image, and programmatically verifying that the calculated checksum matches the expected Mod16 value.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes with checksum settings and BarCodeReader for decoding and validating them. Developers commonly use these APIs to ensure data integrity in logistics, inventory, and point‑of‑sale systems where Codabar with Mod16 checksum is required.
// Prompt: Configure barcode to use Mod16 checksum, generate image, and programmatically verify checksum matches expected Mod16 value.
// Tags: codabar, checksum, mod16, barcode generation, barcode recognition, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Codabar barcode with a Mod16 checksum,
/// saves it as an image, and validates the checksum by decoding the barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, computes the expected checksum,
    /// decodes the image, and compares the actual checksum with the expected value.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder for the generated image
        string tempFolder = Path.Combine(Path.GetTempPath(), "CodabarMod16_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "codabar.png");

        // Data to encode (digits only for simple checksum calculation)
        string data = "12345";

        // Create a barcode generator for Codabar and configure Mod16 checksum
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, data))
        {
            // Enable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            // Set the checksum algorithm to Mod16
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;

            // Optional: specify start/stop symbols (default is A)
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the generated barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Compute the expected Mod16 checksum for the original data
        int sum = 0;
        foreach (char c in data)
        {
            if (char.IsDigit(c))
                sum += c - '0';
        }
        int mod = sum % 16;
        string expectedChecksum = mod < 10 ? mod.ToString() : mod.ToString("X");

        // Decode the barcode image and verify the checksum
        using (var reader = new BarCodeReader(imagePath, DecodeType.Codabar))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // The decoded text includes the checksum digit at the end
                string decoded = result.CodeText;
                string actualChecksum = decoded.Length > 0 ? decoded.Substring(decoded.Length - 1) : "";
                bool matches = string.Equals(actualChecksum, expectedChecksum, StringComparison.OrdinalIgnoreCase);

                Console.WriteLine($"Decoded Text: {decoded}");
                Console.WriteLine($"Expected Checksum: {expectedChecksum}");
                Console.WriteLine($"Actual Checksum: {actualChecksum}");
                Console.WriteLine($"Checksum verification: {(matches ? "PASS" : "FAIL")}");
            }
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress any cleanup exceptions
        }
    }
}
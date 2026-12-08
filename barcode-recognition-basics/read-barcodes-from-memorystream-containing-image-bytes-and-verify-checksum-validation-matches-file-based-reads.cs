// Title: Read barcode from MemoryStream and compare checksum with file read
// Description: Demonstrates generating a Code 11 barcode, saving it to a file and a MemoryStream, then reading both sources to verify that checksum validation yields identical results.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create barcodes, BarCodeReader to decode them, and how to configure checksum validation via BarcodeSettings. Typical use cases include validating data integrity when processing barcodes from different storage mediums such as files, streams, or network sources. Developers often need to ensure consistent decoding results across these sources.
// Prompt: Read barcodes from a MemoryStream containing image bytes and verify checksum validation matches file‑based reads.
// Tags: code11, checksum, barcode, generation, recognition, memorystream, file, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, saving to file and memory stream,
/// reading back with checksum validation, and verifying consistency.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code 11 barcode, reads it from both file and memory,
    /// and checks that checksum values match.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeChecksumDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string filePath = Path.Combine(tempFolder, "code11.png");

        // Barcode content and symbology settings
        string codeText = "123456";
        BaseEncodeType encodeType = EncodeTypes.Code11;
        BaseDecodeType decodeType = DecodeType.Code11;

        // Generate the barcode and save it to both a file and a memory stream
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Adjust barcode size (optional)
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save barcode image to a physical file
            generator.Save(filePath, BarCodeImageFormat.Png);

            // Save barcode image to an in‑memory stream
            using (var memStream = new MemoryStream())
            {
                generator.Save(memStream, BarCodeImageFormat.Png);
                memStream.Position = 0; // Reset stream position for reading

                // ---------- Read barcode from file ----------
                string fileResultText = null;
                string fileChecksum = null;
                using (var fileReader = new BarCodeReader(filePath, decodeType))
                {
                    // Enable default checksum validation
                    fileReader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

                    // Iterate through detected barcodes (expecting one)
                    foreach (BarCodeResult result in fileReader.ReadBarCodes())
                    {
                        fileResultText = result.CodeText;
                        fileChecksum = result.Extended.OneD.CheckSum;
                        Console.WriteLine("File read - CodeText: " + fileResultText);
                        Console.WriteLine("File read - CheckSum: " + fileChecksum);
                    }
                }

                // ---------- Read barcode from memory stream ----------
                string memResultText = null;
                string memChecksum = null;
                using (var memReader = new BarCodeReader(memStream, decodeType))
                {
                    // Enable default checksum validation
                    memReader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

                    // Iterate through detected barcodes (expecting one)
                    foreach (BarCodeResult result in memReader.ReadBarCodes())
                    {
                        memResultText = result.CodeText;
                        memChecksum = result.Extended.OneD.CheckSum;
                        Console.WriteLine("Memory read - CodeText: " + memResultText);
                        Console.WriteLine("Memory read - CheckSum: " + memChecksum);
                    }
                }

                // Verify that both reads produced identical results
                bool match = fileResultText == memResultText && fileChecksum == memChecksum;
                Console.WriteLine("Verification result: " + (match ? "PASS" : "FAIL"));
            }
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Cleanup error: " + ex.Message);
        }
    }
}
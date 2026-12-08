// Title: Batch decode Swiss Post Parcel barcodes with checksum handling
// Description: Demonstrates generating Swiss Post Parcel barcodes, storing them in a temporary folder, and decoding them in batch while handling checksum mismatches.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and the ChecksumValidation setting to manage checksum errors. Typical scenarios include bulk processing of postal barcodes from shared locations, validating data integrity, and handling imperfect scans. Developers working with postal symbologies often need to generate test data, perform batch reads, and gracefully handle checksum discrepancies.
/// Prompt: Perform batch decoding of Swiss Post Parcel international barcodes from a network share and handle checksum mismatches.
/// Tags: swisspostparcel, barcode, batch-decoding, checksum-validation, generation, recognition, csharp, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a set of Swiss Post Parcel barcodes,
/// saves them to a temporary directory, and then decodes each image while
/// handling possible checksum mismatches.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, batch decoding,
    /// and optional cleanup.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for the batch operation
        // --------------------------------------------------------------------
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // --------------------------------------------------------------------
        // Define sample barcodes:
        //   - Correct checksum
        //   - Missing checksum (library will add it)
        //   - Erroneous checksum (library will correct on generation)
        // --------------------------------------------------------------------
        var samples = new List<(string CodeText, string FileName)>
        {
            ("RM999605013CH", "CorrectChecksum.png"),      // valid checksum
            ("RM99960501CH",  "WithoutChecksum.png"),      // missing checksum, library will add
            ("RM999605017CH", "ErroneousChecksum.png")    // wrong checksum, library will correct on generation
        };

        // --------------------------------------------------------------------
        // Generate barcode images and save them to the temporary folder
        // --------------------------------------------------------------------
        foreach (var (codeText, fileName) in samples)
        {
            string filePath = Path.Combine(batchFolder, fileName);
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                generator.Parameters.Barcode.BarHeight.Pixels = 40;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // Build a list of full file paths for the generated images
        // --------------------------------------------------------------------
        var fileList = new List<string>();
        foreach (var (_, fileName) in samples)
        {
            fileList.Add(Path.Combine(batchFolder, fileName));
        }

        // --------------------------------------------------------------------
        // Batch decode each file, first with checksum validation enabled,
        // then with it disabled to detect mismatches.
        // --------------------------------------------------------------------
        foreach (string filePath in fileList)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            Console.WriteLine($"Processing file: {Path.GetFileName(filePath)}");

            // Attempt decoding with checksum validation turned ON
            bool decoded = false;
            try
            {
                using (var reader = new BarCodeReader(filePath, DecodeType.SwissPostParcel))
                {
                    reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"  Decoded (checksum OK): Type={result.CodeTypeName}, Text={result.CodeText}");
                        decoded = true;
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"  Image loading failed: {ex.Message}");
                continue;
            }

            // If no barcode was decoded, retry with checksum validation OFF
            if (!decoded)
            {
                try
                {
                    using (var reader = new BarCodeReader(filePath, DecodeType.SwissPostParcel))
                    {
                        reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            Console.WriteLine($"  Decoded (checksum mismatch): Type={result.CodeTypeName}, Text={result.CodeText}");
                            decoded = true;
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"  Image loading failed on second attempt: {ex.Message}");
                }

                if (!decoded)
                {
                    Console.WriteLine("  No barcode detected.");
                }
            }
        }

        // --------------------------------------------------------------------
        // Cleanup: optionally delete the temporary folder and its contents
        // --------------------------------------------------------------------
        // Directory.Delete(batchFolder, true);
    }
}
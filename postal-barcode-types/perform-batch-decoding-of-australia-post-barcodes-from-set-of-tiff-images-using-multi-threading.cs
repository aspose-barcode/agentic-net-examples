// Title: Batch decode Australia Post barcodes from TIFF images using multithreading
// Description: Demonstrates generating sample Australia Post barcodes, saving them as TIFF files, and decoding them concurrently with multiple CPU cores.
// Category-Description: This example belongs to the Aspose.BarCode batch processing category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for recognition, and the ProcessorSettings class to enable multi‑core execution. Typical scenarios include high‑throughput barcode scanning of image collections, automated mail sorting, and bulk data extraction where developers need efficient, parallel decoding of image files.
// Prompt: Perform batch decoding of Australia Post barcodes from a set of TIFF images using multi‑threading.
// Tags: barcode symbology, decoding, tiff, multithreading, aspose.barcode, australia post

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a set of Australia Post barcode TIFF images
/// and decodes them in parallel using all available processor cores.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // -----------------------------------------------------------------
        // 1. Create a unique temporary folder for the sample TIFF images.
        // -----------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // -----------------------------------------------------------------
        // 2. Generate sample Australia Post barcode TIFF images.
        // -----------------------------------------------------------------
        List<string> barcodeFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"AustraliaPost_{i + 1}.tiff");
            string codeText = $"6201234567ASPOSE{i}";

            // Use BarcodeGenerator to create an Australia Post barcode.
            using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Parameters.Barcode.BarHeight.Pixels = 50f;
                generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;
                generator.Save(filePath, BarCodeImageFormat.Tiff);
            }

            barcodeFiles.Add(filePath);
        }

        // -----------------------------------------------------------------
        // 3. Enable multi‑threading for barcode reading.
        // -----------------------------------------------------------------
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;

        // -----------------------------------------------------------------
        // 4. Decode the barcodes in parallel.
        // -----------------------------------------------------------------
        Parallel.ForEach(barcodeFiles, filePath =>
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }

            try
            {
                // Initialize BarCodeReader for Australia Post symbology.
                using (var reader = new BarCodeReader(filePath, DecodeType.AustraliaPost))
                {
                    reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

                    // Iterate through all detected barcodes in the image.
                    foreach (var result in reader.ReadBarCodes())
                    {
                        // Synchronize console output to avoid interleaved lines.
                        lock (Console.Out)
                        {
                            Console.WriteLine($"File: {Path.GetFileName(filePath)}");
                            Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                            Console.WriteLine($"  CodeText: {result.CodeText}");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Skipping file {Path.GetFileName(filePath)}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {Path.GetFileName(filePath)}: {ex.Message}");
            }
        });

        // -----------------------------------------------------------------
        // 5. Cleanup temporary files and folder.
        // -----------------------------------------------------------------
        try
        {
            foreach (var file in barcodeFiles)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }

            Directory.Delete(tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
        }
    }
}
// Title: Batch decode RM4SCC barcodes from a ZIP archive and generate JSON report
// Description: Demonstrates generating RM4SCC barcode images, compressing them into a ZIP file, then decoding each image from the archive and summarizing the results in JSON.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, ZipArchive for handling compressed files, and BarCodeReader for batch decoding. Developers often need to process large sets of barcode images stored in archives, extract data programmatically, and produce structured reports such as JSON.
// Prompt: Perform batch decoding of RM4SCC barcodes from a compressed ZIP archive and output JSON summary.
// Tags: rm4scc, barcode, batch decoding, zip, json, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates batch generation, compression, and decoding of RM4SCC barcodes,
/// outputting a JSON summary of the decoding results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample RM4SCC barcodes, archives them,
    /// decodes each barcode from the archive, and prints a JSON report.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for sample barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BatchRM4SCC_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample RM4SCC code texts
        List<string> codeTexts = new List<string>
        {
            "123456ASPOSE",
            "ABCDEF1234",
            "HELLOWORLD",
            "RM4SCC2023",
            "TEST12345"
        };

        // Generate barcode images and collect their file paths
        List<string> imagePaths = new List<string>();
        foreach (string text in codeTexts)
        {
            string imagePath = Path.Combine(tempFolder, text + ".png");
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RM4SCC, text))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 50;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
            imagePaths.Add(imagePath);
        }

        // Create ZIP archive containing the generated images
        string zipPath = Path.Combine(Path.GetTempPath(), "RM4SCC_Barcodes_" + Guid.NewGuid().ToString("N") + ".zip");
        using (FileStream zipToCreate = new FileStream(zipPath, FileMode.Create))
        using (ZipArchive archive = new ZipArchive(zipToCreate, ZipArchiveMode.Update))
        {
            foreach (string imgPath in imagePaths)
            {
                if (File.Exists(imgPath))
                {
                    archive.CreateEntryFromFile(imgPath, Path.GetFileName(imgPath));
                }
            }
        }

        // Prepare a list to hold decoding summary items
        List<object> summary = new List<object>();

        // Open the ZIP archive and decode each image entry
        if (File.Exists(zipPath))
        {
            using (FileStream zipToOpen = new FileStream(zipPath, FileMode.Open))
            using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    // Default summary item (failure) – will be replaced on success
                    var item = new
                    {
                        FileName = entry.FullName,
                        Success = false,
                        CodeText = (string)null,
                        CodeTypeName = (string)null,
                        ReadingQuality = (double?)null,
                        ErrorMessage = (string)null
                    };

                    try
                    {
                        // Load entry data into a memory stream
                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (Stream entryStream = entry.Open())
                            {
                                entryStream.CopyTo(ms);
                            }
                            ms.Position = 0;

                            // Decode RM4SCC barcode from the memory stream
                            using (BarCodeReader reader = new BarCodeReader(ms, DecodeType.RM4SCC))
                            {
                                BarCodeResult[] results = reader.ReadBarCodes();
                                if (results.Length > 0)
                                {
                                    BarCodeResult result = results[0];
                                    var successItem = new
                                    {
                                        FileName = entry.FullName,
                                        Success = true,
                                        CodeText = result.CodeText,
                                        CodeTypeName = result.CodeTypeName,
                                        ReadingQuality = result.ReadingQuality,
                                        ErrorMessage = (string)null
                                    };
                                    summary.Add(successItem);
                                    continue;
                                }
                                else
                                {
                                    var failItem = new
                                    {
                                        FileName = entry.FullName,
                                        Success = false,
                                        CodeText = (string)null,
                                        CodeTypeName = (string)null,
                                        ReadingQuality = (double?)null,
                                        ErrorMessage = "No barcode detected"
                                    };
                                    summary.Add(failItem);
                                }
                            }
                        }
                    }
                    catch (ArgumentException ex)
                    {
                        var errorItem = new
                        {
                            FileName = entry.FullName,
                            Success = false,
                            CodeText = (string)null,
                            CodeTypeName = (string)null,
                            ReadingQuality = (double?)null,
                            ErrorMessage = $"Image loading failed: {ex.Message}"
                        };
                        summary.Add(errorItem);
                    }
                    catch (Exception ex)
                    {
                        var errorItem = new
                        {
                            FileName = entry.FullName,
                            Success = false,
                            CodeText = (string)null,
                            CodeTypeName = (string)null,
                            ReadingQuality = (double?)null,
                            ErrorMessage = $"Unexpected error: {ex.Message}"
                        };
                        summary.Add(errorItem);
                    }
                }
            }
        }
        else
        {
            Console.WriteLine("ZIP archive not found.");
            return;
        }

        // Serialize the summary list to formatted JSON and output to console
        string json = JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);
    }
}
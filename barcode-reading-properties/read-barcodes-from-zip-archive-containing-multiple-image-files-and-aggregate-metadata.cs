// Title: Read barcodes from a ZIP archive and collect extended metadata
// Description: Demonstrates how to extract image files from a ZIP archive, decode all supported barcode types using Aspose.BarCode, and aggregate their extended metadata such as QR, Aztec, DotCode, and PDF417 details.
// Category-Description: This example belongs to the Aspose.BarCode reading category, showcasing the BarCodeReader class with DecodeType.AllSupportedTypes. Typical use cases include batch processing of scanned documents, inventory images, or any collection of barcode‑bearing pictures stored in archives. Developers often need to iterate over archive entries, decode barcodes, and capture additional information like structured‑append parameters or macro PDF417 identifiers.
// Prompt: Read barcodes from a zip archive containing multiple image files and aggregate metadata.
// Tags: barcode, read, zip, metadata, aspose.barcode, barcodereader, extended, qr, aztec, dotcode, pdf417

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Holds barcode information and extracted extended metadata for a single image file.
/// </summary>
class BarcodeInfo
{
    public string FileName { get; set; }
    public string CodeTypeName { get; set; }
    public string CodeText { get; set; }
    public Dictionary<string, string> Metadata { get; set; }
}

/// <summary>
/// Demonstrates batch barcode reading from a ZIP archive and metadata aggregation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Processes the ZIP file, reads barcodes, and prints results to the console.
    /// </summary>
    static void Main()
    {
        // Path to the ZIP archive containing barcode images.
        string zipPath = "barcodes.zip";

        // Verify that the ZIP file exists before proceeding.
        if (!File.Exists(zipPath))
        {
            Console.WriteLine($"Zip file not found: {zipPath}");
            return;
        }

        // Collection that will hold information for all decoded barcodes.
        var allInfos = new List<BarcodeInfo>();

        // Open the ZIP archive for reading.
        using (FileStream zipStream = new FileStream(zipPath, FileMode.Open, FileAccess.Read))
        using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
        {
            // Iterate through each entry (file) in the archive.
            foreach (var entry in archive.Entries)
            {
                // Filter supported image extensions.
                string ext = Path.GetExtension(entry.FullName).ToLowerInvariant();
                if (ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".bmp" && ext != ".gif" && ext != ".tif" && ext != ".tiff")
                    continue;

                // Load the image entry into a memory stream.
                using (MemoryStream ms = new MemoryStream())
                {
                    using (Stream entryStream = entry.Open())
                    {
                        entryStream.CopyTo(ms);
                    }
                    ms.Position = 0; // Reset stream position for reading.

                    // Configure the reader to decode all supported barcode types.
                    BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
                    using (BarCodeReader reader = new BarCodeReader(ms, decodeType))
                    {
                        try
                        {
                            // Decode all barcodes present in the image.
                            BarCodeResult[] results = reader.ReadBarCodes();
                            foreach (var result in results)
                            {
                                // Populate basic barcode information.
                                var info = new BarcodeInfo
                                {
                                    FileName = entry.FullName,
                                    CodeTypeName = result.CodeTypeName,
                                    CodeText = result.CodeText,
                                    Metadata = new Dictionary<string, string>()
                                };

                                // ----------- Extract QR code extended metadata -----------
                                var qrExt = result.Extended.QR;
                                if (qrExt != null)
                                {
                                    info.Metadata["QR_BarcodesQuantity"] = qrExt.StructuredAppendModeBarCodesQuantity.ToString();
                                    info.Metadata["QR_BarcodeIndex"] = qrExt.StructuredAppendModeBarCodeIndex.ToString();
                                    info.Metadata["QR_ParityData"] = qrExt.StructuredAppendModeParityData.ToString();
                                }

                                // ----------- Extract Aztec code extended metadata -----------
                                var azExt = result.Extended.Aztec;
                                if (azExt != null)
                                {
                                    info.Metadata["Aztec_IsReaderInitialization"] = azExt.IsReaderInitialization.ToString();
                                    info.Metadata["Aztec_StructuredAppendBarcodeId"] = azExt.StructuredAppendBarcodeId.ToString();
                                    info.Metadata["Aztec_StructuredAppendBarcodesCount"] = azExt.StructuredAppendBarcodesCount.ToString();
                                    info.Metadata["Aztec_StructuredAppendFileId"] = azExt.StructuredAppendFileId ?? string.Empty;
                                }

                                // ----------- Extract DotCode extended metadata -----------
                                var dotExt = result.Extended.DotCode;
                                if (dotExt != null)
                                {
                                    info.Metadata["DotCode_IsReaderInitialization"] = dotExt.IsReaderInitialization.ToString();
                                    info.Metadata["DotCode_StructuredAppendBarcodesCount"] = dotExt.StructuredAppendModeBarcodesCount.ToString();
                                    info.Metadata["DotCode_StructuredAppendBarcodeId"] = dotExt.StructuredAppendModeBarcodeId.ToString();
                                }

                                // ----------- Extract PDF417 extended metadata -----------
                                var pdfExt = result.Extended.Pdf417;
                                if (pdfExt != null)
                                {
                                    info.Metadata["Pdf417_MacroFileID"] = pdfExt.MacroPdf417FileID.ToString();
                                    info.Metadata["Pdf417_MacroSegmentID"] = pdfExt.MacroPdf417SegmentID.ToString();
                                    info.Metadata["Pdf417_MacroSegmentsCount"] = pdfExt.MacroPdf417SegmentsCount.ToString();
                                }

                                // Add the populated info object to the master list.
                                allInfos.Add(info);
                            }
                        }
                        catch (ArgumentException ex)
                        {
                            // Handle cases where the image cannot be processed as a barcode.
                            Console.WriteLine($"Failed to read barcode from {entry.FullName}: {ex.Message}");
                        }
                    }
                }
            }
        }

        // Output the aggregated barcode information to the console.
        foreach (var info in allInfos)
        {
            Console.WriteLine($"File: {info.FileName}");
            Console.WriteLine($"  Type: {info.CodeTypeName}");
            Console.WriteLine($"  Text: {info.CodeText}");
            foreach (var kvp in info.Metadata)
            {
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
            }
            Console.WriteLine();
        }
    }
}
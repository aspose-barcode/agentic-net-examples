// Title: Iterate TIFF frames, decode Aztec barcodes, and export results to JSON
// Description: Demonstrates how to load a multi‑frame TIFF, decode Aztec barcodes from each frame using Aspose.BarCode, and write the decoded data with frame indices to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing the use of BarCodeReader, QualitySettings, and DecodeType to extract barcode information from images. Typical scenarios include processing scanned documents, multi‑page TIFFs, or image streams where each page may contain a barcode. Developers often need to iterate image frames, apply high‑quality decoding, and serialize results for downstream processing or reporting.
// Prompt: On Windows, iterate each frame of a supplied TIFF with System.Drawing, read DecodeType.Aztec with QualitySettings.HighQuality, and save decoded results with frame indices to JSON.
// Tags: aztec, barcode, decoding, tiff, frames, json, aspose.barcode, system.drawing

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Represents a single decoded barcode result, including the source frame index,
/// the type of barcode detected, and the decoded text.
/// </summary>
class DecodedResult
{
    public int FrameIndex { get; set; }
    public string CodeType { get; set; }
    public string CodeText { get; set; }
}

/// <summary>
/// Contains the program entry point that processes a TIFF file, decodes Aztec barcodes
/// from each frame, and writes the aggregated results to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Main method: loads a TIFF, iterates its frames, decodes Aztec barcodes with high quality,
    /// and saves the results (including frame indices) to a JSON file.
    /// </summary>
    static void Main()
    {
        // Determine the TIFF path: use first command‑line argument if provided, otherwise default to "sample.tif".
        string tiffPath = argsLength() > 0 ? args[0] : "sample.tif";

        // Verify that the file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection to hold decoded results from all frames.
        var decodedResults = new List<DecodedResult>();

        // Load the TIFF image using Aspose.Drawing.
        using (Image tiffImage = Image.FromFile(tiffPath))
        {
            // Get the total number of frames (pages) in the TIFF.
            int frameCount = tiffImage.GetFrameCount(FrameDimension.Page);

            // Iterate over each frame.
            for (int i = 0; i < frameCount; i++)
            {
                // Activate the current frame.
                tiffImage.SelectActiveFrame(FrameDimension.Page, i);

                // Convert the active frame to a PNG stream for barcode reading.
                using (var ms = new MemoryStream())
                {
                    tiffImage.Save(ms, ImageFormat.Png);
                    ms.Position = 0;

                    // Initialize the barcode reader for Aztec symbology.
                    using (var reader = new BarCodeReader(ms, DecodeType.Aztec))
                    {
                        // Use high‑quality settings to improve detection accuracy.
                        reader.QualitySettings = QualitySettings.HighQuality;

                        // Read all barcodes present in the current frame.
                        BarCodeResult[] results = reader.ReadBarCodes();

                        // Store each decoded result with its corresponding frame index.
                        foreach (BarCodeResult result in results)
                        {
                            decodedResults.Add(new DecodedResult
                            {
                                FrameIndex = i,
                                CodeType = result.CodeTypeName,
                                CodeText = result.CodeText
                            });
                        }
                    }
                }
            }
        }

        // Serialize the list of results to a formatted JSON string.
        string jsonOutput = JsonSerializer.Serialize(decodedResults, new JsonSerializerOptions { WriteIndented = true });

        // Determine the output file path (same directory as the source TIFF).
        string outputPath = Path.Combine(Path.GetDirectoryName(tiffPath) ?? "", "decoded_results.json");

        // Write the JSON data to disk.
        File.WriteAllText(outputPath, jsonOutput);
        Console.WriteLine($"Decoded results saved to: {outputPath}");
    }

    // Helper method to get the count of command‑line arguments (excluding the executable name).
    static int argsLength()
    {
        return Environment.GetCommandLineArgs().Length - 1;
    }

    // Helper property to expose the command‑line arguments array.
    static string[] args
    {
        get { return Environment.GetCommandLineArgs(); }
    }
}
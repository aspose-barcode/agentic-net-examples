// Title: Read Han Xin barcode from JPEG and export to Markdown
// Description: Demonstrates how to load a saved Han Xin barcode image, decode it using Aspose.BarCode, and write the extracted code text into a markdown file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with specific DecodeType settings. Typical use cases include batch processing of scanned barcode images and generating human‑readable reports. Developers often need to read various symbologies from image files and output results in formats such as markdown, JSON, or CSV.
// Prompt: Read a previously saved Han Xin JPEG image with BarCodeReader and write the decoded CodeText to a markdown file.
// Tags: hanxin, barcode, reading, markdown, aspose.barcode, barcodereader, decodetype

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a Han Xin barcode from an image file and writes the decoded text to a markdown document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for the image path and output markdown file.
    /// </summary>
    /// <param name="args">args[0] – path to the JPEG image; args[1] – path to the markdown output file.</param>
    static void Main(string[] args)
    {
        // Determine input image path and output markdown file path, using defaults if not provided.
        string imagePath = args.Length > 0 ? args[0] : "hanxin.jpg";
        string markdownPath = args.Length > 1 ? args[1] : "decoded.md";

        // Verify that the specified image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize markdown content with a header.
        string markdownContent = "# Decoded Barcodes\n\n";

        try
        {
            // Create a BarCodeReader for the image, specifying the Han Xin symbology.
            using (var reader = new BarCodeReader(imagePath, DecodeType.HanXin))
            {
                // Read all barcodes found in the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcodes were detected, note that in the markdown.
                if (results.Length == 0)
                {
                    markdownContent += "No barcodes detected.\n";
                }
                else
                {
                    // Append each decoded barcode to the markdown content.
                    for (int i = 0; i < results.Length; i++)
                    {
                        markdownContent += $"- **Barcode {i + 1}**: `{results[i].CodeText}`\n";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during barcode reading and add them to the markdown.
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
            markdownContent += $"Error: {ex.Message}\n";
        }

        try
        {
            // Write the assembled markdown content to the specified file.
            File.WriteAllText(markdownPath, markdownContent);
            Console.WriteLine($"Decoded text written to: {markdownPath}");
        }
        catch (Exception ex)
        {
            // Log any errors that occur while writing the markdown file.
            Console.WriteLine($"Error writing markdown file: {ex.Message}");
        }
    }
}
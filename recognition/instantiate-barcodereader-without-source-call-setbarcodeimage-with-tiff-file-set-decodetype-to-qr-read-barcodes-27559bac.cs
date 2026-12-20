// Title: Read QR Code from TIFF using BarCodeReader and output JSON report
// Description: This example generates a QR barcode, saves it as a TIFF image, reads it with BarCodeReader, and outputs the decoded information as JSON.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition workflow, covering image generation, setting image source, specifying decode types, and extracting results. Uses BarcodeGenerator, BarCodeReader, DecodeType, and JSON serialization. Ideal for developers needing to read specific symbologies from image files and produce structured reports.
// Prompt: Instantiate BarCodeReader without source, call SetBarCodeImage with TIFF file, set DecodeType to QR, read barcodes, generate JSON report.
// Tags: qr,barcode,recognition,tiff,json,aspose.barcode,decode,read,generate

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a QR code from a TIFF image using Aspose.BarCode and producing a JSON report.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a QR barcode TIFF, reads it, and prints decoded data as JSON.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated TIFF image
        string tiffPath = Path.Combine(tempFolder, "qr_code.tiff");

        // Generate a QR barcode with the text "Hello Aspose" and save it as a TIFF file
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
        {
            generator.Save(tiffPath, BarCodeImageFormat.Tiff);
        }

        // Verify that the TIFF file was created successfully
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine("Failed to create the TIFF file.");
            return;
        }

        // Prepare a list to hold the recognition results
        List<BarcodeInfo> results = new List<BarcodeInfo>();

        // Initialize BarCodeReader without an image source
        using (var reader = new BarCodeReader())
        {
            // Assign the TIFF image to the reader
            reader.SetBarCodeImage(tiffPath);

            // Restrict decoding to QR codes only
            reader.SetBarCodeReadType(DecodeType.QR);

            // Iterate through all detected barcodes and collect their information
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                results.Add(new BarcodeInfo
                {
                    CodeTypeName = result.CodeTypeName,
                    CodeText = result.CodeText,
                    ReadingQuality = result.ReadingQuality
                });
            }
        }

        // Serialize the results to a formatted JSON string
        string jsonReport = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(jsonReport);

        // Attempt to clean up temporary files and folder
        try
        {
            File.Delete(tiffPath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome
        }
    }

    // Simple DTO for JSON serialization of barcode information
    private class BarcodeInfo
    {
        public string CodeTypeName { get; set; }
        public string CodeText { get; set; }
        public double ReadingQuality { get; set; }
    }
}
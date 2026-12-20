// Title: Read QR Barcode with Max Quality Settings and Export JSON Results
// Description: Demonstrates loading a barcode image, applying Aspose.BarCode high‑quality recognition settings, and outputting detailed barcode information as JSON.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating how to configure QualitySettings (including Deconvolution and ComplexBackground) for optimal barcode detection. It uses BarCodeReader, QualitySettings, and related enums to handle various symbologies, a common requirement for developers needing precise barcode extraction and structured result export.
// Prompt: Load a barcode image, use QualitySettings.MaxQuality, set Deconvolution to DeconvolutionMode.Normal and set ComplexBackground to ComplexBackgroundMode.Enabled, read barcodes, and export detailed JSON of each result.
// Tags: qr,barcode,recognition,qualitysettings,json,aspose.barcode,deconvolution,complexbackground

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode;

/// <summary>
/// Demonstrates barcode generation, high‑quality recognition, and JSON serialization of results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, reads it with max quality settings,
    /// and prints detailed information for each detected barcode in JSON format.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a temporary directory for sample files
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Path for the generated barcode image
        string imagePath = Path.Combine(tempDir, "sample.png");

        // --------------------------------------------------------------------
        // Generate a sample QR barcode image
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample Text"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Prepare a list to hold result information for JSON serialization
        var resultInfos = new List<BarcodeResultInfo>();

        // --------------------------------------------------------------------
        // Read the barcode with high‑quality settings
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Apply the MaxQuality preset and customize specific options
            reader.QualitySettings = QualitySettings.MaxQuality;
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Normal;
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

            // Perform recognition and retrieve all detected barcodes
            BarCodeResult[] results = reader.ReadBarCodes();

            // Extract detailed information from each result
            foreach (BarCodeResult result in results)
            {
                var rect = result.Region.Rectangle;
                var info = new BarcodeResultInfo
                {
                    CodeText = result.CodeText,
                    CodeTypeName = result.CodeTypeName,
                    ReadingQuality = result.ReadingQuality,
                    Angle = result.Region.Angle,
                    X = rect.X,
                    Y = rect.Y,
                    Width = rect.Width,
                    Height = rect.Height
                };
                resultInfos.Add(info);
            }
        }

        // --------------------------------------------------------------------
        // Serialize results to formatted JSON and output to console
        // --------------------------------------------------------------------
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(resultInfos, jsonOptions);
        Console.WriteLine(json);
    }
}

/// <summary>
/// Simple DTO for serializing barcode detection details to JSON.
/// </summary>
class BarcodeResultInfo
{
    public string CodeText { get; set; }
    public string CodeTypeName { get; set; }
    public double ReadingQuality { get; set; }
    public double Angle { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}
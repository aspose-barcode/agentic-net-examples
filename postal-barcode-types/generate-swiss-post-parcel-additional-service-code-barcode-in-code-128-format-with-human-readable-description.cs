// Title: Generate Swiss Post Parcel Additional Service Code Barcode (Code 128)
// Description: Creates a Code 128 barcode for a Swiss Post parcel additional service code and adds a human‑readable caption.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation and recognition for logistics applications. It uses BarcodeGenerator to create a Code 128 image, configures visual parameters such as X‑dimension, bar height, and caption, then validates the result with BarCodeReader. Developers working with shipping labels, parcel tracking, or custom service codes commonly use these APIs to produce and verify barcodes in .NET.
// Prompt: Generate a Swiss Post Parcel additional service code barcode in Code 128 format with human‑readable description.
// Tags: barcode, code128, swisspost, additional-service, generation, recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a Swiss Post parcel additional service code barcode
/// in Code 128 format with a human‑readable caption, then read it back for verification.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it as PNG,
    /// and reads it back to confirm the encoded data.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "SwissPostAdditionalService.png");

        // Service code and its human‑readable description.
        string serviceCode = "0327"; // Return receipt (AR)
        string description = "AR";

        // ------------------------------------------------------------
        // Generate Code128 barcode for the additional service code.
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, serviceCode))
        {
            // Set visual dimensions of the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Hide the automatic Code128 text (we will use a custom caption).
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the caption that appears above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Left;
            generator.Parameters.CaptionAbove.Text = description;
            generator.Parameters.CaptionAbove.Font.Size.Pixels = 24f;
            generator.Parameters.CaptionAbove.Font.Style = FontStyle.Bold;

            // Save the generated barcode image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");

        // ------------------------------------------------------------
        // Read back the barcode to verify its content.
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, serviceCode))
        {
            using (var reader = new BarCodeReader(generator.GenerateBarCodeImage(), DecodeType.Code128))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Detected type: {result.CodeTypeName}, Data: {result.CodeText}");
                }
            }
        }
    }
}
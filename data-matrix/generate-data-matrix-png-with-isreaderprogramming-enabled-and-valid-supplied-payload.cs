// Title: Generate Data Matrix barcode with reader programming enabled
// Description: Demonstrates creating a Data Matrix barcode PNG with the IsReaderProgramming flag set, using a supplied payload. Shows how to configure dimensions and save the image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce Data Matrix symbology with advanced options such as reader programming. Developers working with 2‑D barcodes can learn to set X‑dimension, enable IsReaderProgramming, and export to common image formats like PNG. Useful for applications that need to embed data for scanners that require reader programming mode.
// Prompt: Generate a Data Matrix PNG with IsReaderProgramming enabled and valid supplied payload.
// Tags: datamatrix, barcode, generation, png, isreaderprogramming, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode PNG with reader programming enabled.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image
        string filePath = Path.Combine(outputDir, "DataMatrixReaderProgramming.png");

        // Define the payload to encode in the Data Matrix barcode
        string payload = "SamplePayload123";

        // Initialize the barcode generator for Data Matrix symbology with the given payload
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DataMatrix, payload))
        {
            // Set the X-dimension (module size) in pixels
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Enable reader programming mode for the Data Matrix barcode
            gen.Parameters.Barcode.DataMatrix.IsReaderProgramming = true;

            // Save the generated barcode as a PNG file at the specified location
            gen.Save(filePath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Data Matrix barcode saved to: {filePath}");
    }
}
// Title: Demonstrate disabling StripFNC to retain FNC symbols in barcode decoding
// Description: Shows how to generate a Code128 barcode, read it with BarCodeReader.StripFNC set to false, and display the decoded text without stripping FNC characters.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader and its BarcodeSettings to control FNC symbol handling. Developers working with barcode scanning often need to preserve or remove Function Code (FNC) characters depending on application requirements; this snippet demonstrates configuring the StripFNC property, a common task when exact data fidelity is required. It uses BarcodeGenerator for creation and BarCodeReader for decoding, typical in image‑to‑text workflows.
// Prompt: Set BarCodeReader.StripFNC to false to remove FNC symbols from decoded results.
// Tags: barcode, stripfnc, code128, barcodegeneration, barcoderecognition, aspose.barcode, fnc

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code128 barcode, reads it with StripFNC disabled,
/// and outputs the decoded information.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeFncDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "code128.png");

        // Generate a Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Read the barcode with StripFNC set to false (FNC symbols are retained in the result)
        Console.WriteLine("Reading barcode with StripFNC = false");
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Configure the reader to keep FNC characters in the decoded text
            reader.BarcodeSettings.StripFNC = false;

            // Iterate through all detected barcodes (only one in this case)
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }

        // Optional cleanup of temporary files and folder
        try
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}
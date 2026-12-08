// Title: Read BMP Code128 barcode, strip FNC symbols, calculate quality, and save cleaned text with metrics
// Description: Demonstrates how to generate a Code128 barcode image, read it while stripping FNC symbols, enable symbol quality calculation, and write the cleaned text and quality metrics to a file.
// Category-Description: This example belongs to the Aspose.BarCode reading and quality assessment category. It showcases the use of BarcodeGenerator, BarCodeReader, and QualitySettings to process barcodes, calculate reading quality, and retrieve ISO symbol quality values. Developers working with barcode validation, data cleaning, or quality reporting can use these APIs to ensure accurate barcode extraction.
// Prompt: Read a BMP Code128 barcode, strip FNC symbols, calculate quality, and save cleaned text with metrics. Enable CalculateSymbolQuality and persist the available IsoSymbolQuality values.
// Tags: code128, barcode, reading, quality, stripfnc, bmp, aspose.barcode, csharp

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code128 barcode, reads it while stripping FNC symbols,
/// calculates symbol quality, and writes the cleaned text and quality metrics to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, reading, and result persistence.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working directory
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the generated image and the result text file
        string imagePath = Path.Combine(workDir, "code128.bmp");
        string resultPath = Path.Combine(workDir, "result.txt");

        // Generate a simple Code128 barcode (no FNC symbols) and save it as BMP
        string originalText = "Aspose123";
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, originalText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize a reader for the BMP image, targeting Code128 symbology
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Configure the reader to strip FNC symbols from the decoded text
            reader.BarcodeSettings.StripFNC = true;

            // Dynamically enable CalculateSymbolQuality if the property is present
            PropertyInfo calcProp = reader.QualitySettings.GetType().GetProperty("CalculateSymbolQuality");
            if (calcProp != null && calcProp.CanWrite)
            {
                calcProp.SetValue(reader.QualitySettings, true);
            }

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each result's cleaned text and quality metrics to the output file
            using (StreamWriter writer = new StreamWriter(resultPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"CleanedText:{result.CodeText}");
                    writer.WriteLine($"Confidence:{result.Confidence}");
                    writer.WriteLine($"ReadingQuality:{result.ReadingQuality}");

                    // Attempt to retrieve IsoSymbolQuality if the property exists
                    PropertyInfo isoProp = result.GetType().GetProperty("IsoSymbolQuality");
                    if (isoProp != null && isoProp.CanRead)
                    {
                        object isoValue = isoProp.GetValue(result);
                        writer.WriteLine($"IsoSymbolQuality:{isoValue}");
                    }

                    writer.WriteLine(); // Blank line as a separator between results
                }
            }
        }

        // Inform the user where the result file has been written
        Console.WriteLine($"Result written to: {resultPath}");
    }
}
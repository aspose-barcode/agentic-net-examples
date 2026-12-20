// Title: Decode BMP barcode using most common types with limited CPU cores
// Description: Demonstrates reading a BMP image containing a barcode using Aspose.BarCode's most common decode types, configuring the processor to use up to four cores, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the BarCodeReader class with DecodeType.MostCommonTypes and the ProcessorSettings configuration to control multithreading. Typical use cases include batch processing of images on constrained hardware, where developers need to limit CPU usage while extracting barcode data and persisting results.
// Prompt: Read a supplied BMP using DecodeType.MostCommonTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=4); save decoded text to a local file.
// Tags: barcode, decode, bmp, mostcommontypes, processorsettings, multithreading, file-output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads a BMP image, decodes any barcodes using the most common
/// decode types, limits the processing to a maximum of four CPU cores, and writes the
/// decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts optional command‑line arguments for input and output file paths.
    /// </summary>
    /// <param name="args">
    /// args[0] – path to the BMP image to decode (optional).<br/>
    /// args[1] – path to the output text file (optional).
    /// </param>
    static void Main(string[] args)
    {
        // Determine input BMP path; use a temporary file if none provided
        string inputPath = args.Length > 0 ? args[0] : Path.Combine(Path.GetTempPath(), "temp.bmp");
        // Determine output text file path; default to the current directory
        string outputPath = args.Length > 1 ? args[1] : Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // If the input file does not exist, generate a sample barcode image for demonstration
        if (!File.Exists(inputPath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Save(inputPath, BarCodeImageFormat.Bmp);
            }
        }

        // Configure processor settings: disable automatic core usage and limit to 4 cores
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 4;

        // Use the most common decode types to recognize a wide range of barcodes
        BaseDecodeType decodeType = DecodeType.MostCommonTypes;

        // Create a reader for the input image and perform barcode detection
        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded barcode text to the output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }
        }

        // Inform the user where the decoded text was saved
        Console.WriteLine($"Decoded text saved to: {outputPath}");
    }
}
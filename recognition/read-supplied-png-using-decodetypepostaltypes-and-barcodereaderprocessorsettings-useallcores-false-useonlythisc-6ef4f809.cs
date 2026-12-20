using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main()
    {
        // Input PNG file path (adjust as needed)
        string inputPath = "input.png";
        // Output text file path
        string outputPath = "decoded.txt";

        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure multithreaded processor settings
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 4;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 5;

        // Create reader for PostalTypes decode
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.PostalTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Write each decoded text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}
using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

class Program
{
    static void Main(string[] args)
    {
        // Input image path (PNG) and output text file path
        string imagePath = args.Length > 0 ? args[0] : "input.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Prepare a list of decode types to attempt; include common symbologies
        BaseDecodeType[] decodeTypes = new BaseDecodeType[]
        {
            DecodeType.QR,
            DecodeType.Code128,
            DecodeType.Aztec,
            DecodeType.Pdf417,
            DecodeType.DataMatrix,
            DecodeType.MicroQR,
            DecodeType.Planet
        };

        using (var reader = new BarCodeReader(imagePath, decodeTypes))
        {
            // Set required quality settings
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            BarCodeResult[] results = reader.ReadBarCodes();

            var sb = new StringBuilder();
            foreach (BarCodeResult result in results)
            {
                sb.AppendLine(result.CodeText);
            }

            try
            {
                File.WriteAllText(outputPath, sb.ToString());
                Console.WriteLine($"Decoded text written to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}
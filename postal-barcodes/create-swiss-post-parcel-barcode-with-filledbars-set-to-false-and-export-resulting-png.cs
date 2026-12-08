using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        // Define output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostParcel.png");

        // Sample Swiss Post Parcel code (International Mail example)
        string codeText = "RM999605013CH";

        // Generate the barcode with FilledBars set to false
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codeText))
        {
            // Optional visual settings
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Set bars to be empty (not filled)
            generator.Parameters.Barcode.FilledBars = false;

            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Swiss Post Parcel barcode saved to: {outputPath}");
    }
}
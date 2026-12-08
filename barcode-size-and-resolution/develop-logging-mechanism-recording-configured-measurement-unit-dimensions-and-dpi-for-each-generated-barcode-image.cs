using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare output folder
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeLog_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define barcode configurations
        var configs = new List<BarcodeConfig>
        {
            new BarcodeConfig
            {
                CodeText = "Sample1",
                EncodeType = EncodeTypes.Code128,
                XDimensionPixels = 3f,
                ResolutionDpi = 96f,
                ImageWidthPixels = 300f,
                ImageHeightPixels = 150f
            },
            new BarcodeConfig
            {
                CodeText = "Sample2",
                EncodeType = EncodeTypes.DataMatrix,
                XDimensionMillimeters = 2f,
                ResolutionDpi = 300f,
                ImageWidthMillimeters = 50f,
                ImageHeightMillimeters = 30f
            },
            new BarcodeConfig
            {
                CodeText = "Sample3",
                EncodeType = EncodeTypes.QR,
                XDimensionInches = 0.05f,
                ResolutionDpi = 200f,
                ImageWidthInches = 2f,
                ImageHeightInches = 2f
            }
        };

        foreach (var cfg in configs)
        {
            string filePath = Path.Combine(outputDir, $"{cfg.CodeText}_{Guid.NewGuid().ToString("N")}.png");

            using (var generator = new BarcodeGenerator(cfg.EncodeType, cfg.CodeText))
            {
                // Set XDimension based on provided unit
                if (cfg.XDimensionPixels.HasValue) generator.Parameters.Barcode.XDimension.Pixels = cfg.XDimensionPixels.Value;
                if (cfg.XDimensionMillimeters.HasValue) generator.Parameters.Barcode.XDimension.Millimeters = cfg.XDimensionMillimeters.Value;
                if (cfg.XDimensionInches.HasValue) generator.Parameters.Barcode.XDimension.Inches = cfg.XDimensionInches.Value;
                if (cfg.XDimensionPoints.HasValue) generator.Parameters.Barcode.XDimension.Point = cfg.XDimensionPoints.Value;
                if (cfg.XDimensionDocument.HasValue) generator.Parameters.Barcode.XDimension.Document = cfg.XDimensionDocument.Value;

                // Set resolution (DPI)
                generator.Parameters.Resolution = cfg.ResolutionDpi;

                // Set image size if specified
                if (cfg.ImageWidthPixels.HasValue) generator.Parameters.ImageWidth.Pixels = cfg.ImageWidthPixels.Value;
                if (cfg.ImageWidthMillimeters.HasValue) generator.Parameters.ImageWidth.Millimeters = cfg.ImageWidthMillimeters.Value;
                if (cfg.ImageWidthInches.HasValue) generator.Parameters.ImageWidth.Inches = cfg.ImageWidthInches.Value;
                if (cfg.ImageWidthPoints.HasValue) generator.Parameters.ImageWidth.Point = cfg.ImageWidthPoints.Value;
                if (cfg.ImageWidthDocument.HasValue) generator.Parameters.ImageWidth.Document = cfg.ImageWidthDocument.Value;

                if (cfg.ImageHeightPixels.HasValue) generator.Parameters.ImageHeight.Pixels = cfg.ImageHeightPixels.Value;
                if (cfg.ImageHeightMillimeters.HasValue) generator.Parameters.ImageHeight.Millimeters = cfg.ImageHeightMillimeters.Value;
                if (cfg.ImageHeightInches.HasValue) generator.Parameters.ImageHeight.Inches = cfg.ImageHeightInches.Value;
                if (cfg.ImageHeightPoints.HasValue) generator.Parameters.ImageHeight.Point = cfg.ImageHeightPoints.Value;
                if (cfg.ImageHeightDocument.HasValue) generator.Parameters.ImageHeight.Document = cfg.ImageHeightDocument.Value;

                // Save barcode image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Log configuration details
            Console.WriteLine("Generated barcode: {0}", cfg.CodeText);
            Console.WriteLine("File: {0}", filePath);
            Console.WriteLine("Resolution (DPI): {0}", cfg.ResolutionDpi);
            Console.WriteLine("XDimension: {0}", GetUnitInfo(cfg));
            Console.WriteLine("Image Width: {0}", GetSizeInfo(
                cfg.ImageWidthPixels, cfg.ImageWidthMillimeters, cfg.ImageWidthInches,
                cfg.ImageWidthPoints, cfg.ImageWidthDocument));
            Console.WriteLine("Image Height: {0}", GetSizeInfo(
                cfg.ImageHeightPixels, cfg.ImageHeightMillimeters, cfg.ImageHeightInches,
                cfg.ImageHeightPoints, cfg.ImageHeightDocument));
            Console.WriteLine(new string('-', 40));
        }

        Console.WriteLine("All barcodes generated in: " + outputDir);
    }

    static string GetUnitInfo(BarcodeConfig cfg)
    {
        if (cfg.XDimensionPixels.HasValue) return $"{cfg.XDimensionPixels.Value} Pixels";
        if (cfg.XDimensionMillimeters.HasValue) return $"{cfg.XDimensionMillimeters.Value} Millimeters";
        if (cfg.XDimensionInches.HasValue) return $"{cfg.XDimensionInches.Value} Inches";
        if (cfg.XDimensionPoints.HasValue) return $"{cfg.XDimensionPoints.Value} Points";
        if (cfg.XDimensionDocument.HasValue) return $"{cfg.XDimensionDocument.Value} Document";
        return "Default (Millimeters)";
    }

    static string GetSizeInfo(float? pixels, float? millimeters, float? inches, float? points, float? document)
    {
        if (pixels.HasValue) return $"{pixels.Value} Pixels";
        if (millimeters.HasValue) return $"{millimeters.Value} Millimeters";
        if (inches.HasValue) return $"{inches.Value} Inches";
        if (points.HasValue) return $"{points.Value} Points";
        if (document.HasValue) return $"{document.Value} Document";
        return "Default";
    }
}

class BarcodeConfig
{
    public string CodeText { get; set; }
    public BaseEncodeType EncodeType { get; set; }

    public float? XDimensionPixels { get; set; }
    public float? XDimensionMillimeters { get; set; }
    public float? XDimensionInches { get; set; }
    public float? XDimensionPoints { get; set; }
    public float? XDimensionDocument { get; set; }

    public float ResolutionDpi { get; set; }

    public float? ImageWidthPixels { get; set; }
    public float? ImageWidthMillimeters { get; set; }
    public float? ImageWidthInches { get; set; }
    public float? ImageWidthPoints { get; set; }
    public float? ImageWidthDocument { get; set; }

    public float? ImageHeightPixels { get; set; }
    public float? ImageHeightMillimeters { get; set; }
    public float? ImageHeightInches { get; set; }
    public float? ImageHeightPoints { get; set; }
    public float? ImageHeightDocument { get; set; }
}
// Title: Generate GS1 Composite barcode with configurable linear component
// Description: Demonstrates reading a linear component type from a config file and creating a GS1 Composite barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to combine linear and 2D components into a GS1 Composite symbology. It uses BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters to customize component types, a common requirement for retail and logistics applications that need GS1‑compliant barcodes.
// Prompt: Allow users to select linear component type via configuration file and generate corresponding GS1 Composite barcode.
// Tags: barcode, gs1, composite, generation, png, aspose.barcode, encodetypes, configuration

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode where the linear component type is read from a configuration file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads configuration, builds the composite code, generates the barcode image, and reads it back for verification.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Load linear component type from configuration file (config.txt)
        // ------------------------------------------------------------
        string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.txt");
        string linearComponentName = "GS1Code128"; // default value if config missing

        if (File.Exists(configPath))
        {
            // Parse each line looking for "LinearComponent=..."
            foreach (var line in File.ReadAllLines(configPath))
            {
                var parts = line.Split('=', 2);
                if (parts.Length == 2 && parts[0].Trim().Equals("LinearComponent", StringComparison.OrdinalIgnoreCase))
                {
                    linearComponentName = parts[1].Trim();
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("Config file not found. Using default linear component: GS1Code128");
        }

        // ------------------------------------------------------------
        // Resolve the EncodeTypes field that matches the requested component
        // ------------------------------------------------------------
        var fieldInfo = typeof(EncodeTypes).GetField(linearComponentName);
        BaseEncodeType linearEncodeType = fieldInfo != null
            ? (BaseEncodeType)fieldInfo.GetValue(null)
            : EncodeTypes.GS1Code128; // fallback to default if name not found

        // ------------------------------------------------------------
        // Sample linear code texts for each supported symbology
        // ------------------------------------------------------------
        var sampleTexts = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "EAN8", "20123451" },
            { "UPCA", "001234567895" },
            { "EAN13", "2001234567893" },
            { "UPCE", "04252614" },
            { "GS1Code128", "(01)01234567890128" },
            { "DatabarOmniDirectional", "(01)24012345678905" },
            { "DatabarStackedOmniDirectional", "(01)24012345678905" },
            { "DatabarStacked", "(01)24012345678905" },
            { "DatabarLimited", "(01)24012345678905" },
            { "DatabarExpanded", "(01)24012345678905" },
            { "DatabarExpandedStacked", "(01)24012345678905" }
        };

        // Choose the appropriate linear text based on the selected component
        string linearCodeText = sampleTexts.ContainsKey(linearComponentName)
            ? sampleTexts[linearComponentName]
            : "(01)01234567890128";

        // ------------------------------------------------------------
        // Define the 2D component text (fixed sample for this demo)
        // ------------------------------------------------------------
        string twoDCodeText = "(10)ABCD0123(240)0123456789";

        // ------------------------------------------------------------
        // Build the full GS1 Composite code text (linear|2D)
        // ------------------------------------------------------------
        string compositeCodeText = $"{linearCodeText}|{twoDCodeText}";

        // ------------------------------------------------------------
        // Output file path for the generated barcode image
        // ------------------------------------------------------------
        string outputPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GS1Composite.png");

        // ------------------------------------------------------------
        // Generate the GS1 Composite barcode image
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, compositeCodeText))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure component types
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = linearEncodeType;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Allow non‑GS1 encoding for the 2D part (required for this sample)
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");

        // ------------------------------------------------------------
        // Read back the generated barcode and display its metadata
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(outputPath, DecodeType.GS1CompositeBar))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine("=== Recognized GS1 Composite Barcode ===");
                Console.WriteLine($"Linear Component Type: {result.Extended.GS1CompositeBar.OneDType}");
                Console.WriteLine($"Linear Component Text: {result.Extended.GS1CompositeBar.OneDCodeText}");
                Console.WriteLine($"2D Component Type: {result.Extended.GS1CompositeBar.TwoDType}");
                Console.WriteLine($"2D Component Text: {result.Extended.GS1CompositeBar.TwoDCodeText}");
            }
        }
    }
}
// Title: AutoSizeMode.Nearest Image Dimension Verification
// Description: Demonstrates how to generate DataMatrix barcodes with AutoSizeMode.Nearest and verify the resulting image dimensions match expected values.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, AutoSizeMode, and image size parameters. Developers often need to ensure that barcode images are generated with precise dimensions for layout or printing purposes. The snippet shows setting image width, height, XDimension, and retrieving the bitmap size for validation.
// Prompt: Write unit tests that compare expected and actual image dimensions after applying AutoSizeMode.Nearest with given parameters.
// Tags: datamatrix, autosizemode, image-dimensions, barcode-generation, aspose.barcode, unit-test, png, bitmap

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Contains a simple test harness that generates DataMatrix barcodes using
/// <see cref="AutoSizeMode.Nearest"/> and validates the produced image dimensions
/// against expected values.
/// </summary>
class Program
{
    /// <summary>
    /// Represents a single test case with input parameters and expected output dimensions.
    /// </summary>
    class TestCase
    {
        public string CodeText { get; set; }
        public float ImageWidthPixels { get; set; }
        public float ImageHeightPixels { get; set; }
        public float XDimensionPixels { get; set; }
        public int ExpectedWidth { get; set; }
        public int ExpectedHeight { get; set; }
    }

    /// <summary>
    /// Entry point of the example. Builds a list of <see cref="TestCase"/> objects,
    /// runs each test, and reports the overall result.
    /// </summary>
    static void Main()
    {
        // Define test scenarios with varying code texts and size parameters.
        var tests = new List<TestCase>
        {
            new TestCase
            {
                CodeText = "Test1",
                ImageWidthPixels = 300f,
                ImageHeightPixels = 150f,
                XDimensionPixels = 3f,
                ExpectedWidth = 300,
                ExpectedHeight = 150
            },
            new TestCase
            {
                CodeText = "LongerCodeTextExample",
                ImageWidthPixels = 500f,
                ImageHeightPixels = 200f,
                XDimensionPixels = 2f,
                ExpectedWidth = 500,
                ExpectedHeight = 200
            },
            new TestCase
            {
                CodeText = "1234567890",
                ImageWidthPixels = 250f,
                ImageHeightPixels = 250f,
                XDimensionPixels = 4f,
                ExpectedWidth = 250,
                ExpectedHeight = 250
            }
        };

        int failed = 0;
        int index = 1;

        // Execute each test case and count failures.
        foreach (var test in tests)
        {
            bool passed = RunTest(test, index);
            if (!passed) failed++;
            index++;
        }

        // Summarize test run results.
        Console.WriteLine($"TOTAL: {tests.Count} tests, FAILED: {failed}");
    }

    /// <summary>
    /// Generates a barcode for the supplied <see cref="TestCase"/>, saves it to a memory stream,
    /// loads it into a <see cref="Bitmap"/>, and compares the actual dimensions with the expected ones.
    /// </summary>
    /// <param name="test">The test case containing input parameters and expected dimensions.</param>
    /// <param name="testNumber">Sequential identifier for reporting.</param>
    /// <returns>True if the actual dimensions match the expected values; otherwise false.</returns>
    static bool RunTest(TestCase test, int testNumber)
    {
        try
        {
            // Initialize the barcode generator with DataMatrix symbology.
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, test.CodeText))
            {
                // Apply AutoSizeMode.Nearest and set size-related parameters.
                generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                generator.Parameters.ImageWidth.Pixels = test.ImageWidthPixels;
                generator.Parameters.ImageHeight.Pixels = test.ImageHeightPixels;
                generator.Parameters.Barcode.XDimension.Pixels = test.XDimensionPixels;

                // Save the generated barcode to a memory stream in PNG format.
                using (var ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);
                    ms.Position = 0;

                    // Load the image from the stream to inspect its dimensions.
                    using (var bitmap = new Bitmap(ms))
                    {
                        int actualWidth = bitmap.Width;
                        int actualHeight = bitmap.Height;

                        bool widthMatch = actualWidth == test.ExpectedWidth;
                        bool heightMatch = actualHeight == test.ExpectedHeight;

                        if (widthMatch && heightMatch)
                        {
                            Console.WriteLine($"Test {testNumber}: PASS (Width={actualWidth}, Height={actualHeight})");
                            return true;
                        }
                        else
                        {
                            Console.WriteLine($"Test {testNumber}: FAIL");
                            Console.WriteLine($"  Expected Width={test.ExpectedWidth}, Height={test.ExpectedHeight}");
                            Console.WriteLine($"  Actual   Width={actualWidth}, Height={actualHeight}");
                            return false;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Test {testNumber}: EXCEPTION - {ex.Message}");
            return false;
        }
    }
}
using System;
using System.IO;
using NUnit.Framework;
using Tren.Core.Track;

namespace Tren.Core.Tests
{
    public class TrackLayoutTests
    {
        private static string TestLinePath()
        {
            var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (dir != null)
            {
                var candidate = Path.Combine(dir.FullName, "Assets", "Data", "Tracks", "test_line.json");
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }
            throw new FileNotFoundException("test_line.json nu a fost găsit.");
        }

        private static TrackLayout LoadTestLine() => TrackLayout.FromJson(File.ReadAllText(TestLinePath()));

        [Test]
        public void TestLine_LoadsWithExpectedTotalLength()
        {
            var track = LoadTestLine();
            Assert.AreEqual(5, track.Segments.Count);
            Assert.AreEqual(3000.0, track.TotalLengthMeters, 1e-9);
        }

        [Test]
        public void TestLine_HasTwoCurvesAndAGrade()
        {
            var track = LoadTestLine();
            int curves = 0, grades = 0;
            foreach (var s in track.Segments)
            {
                if (s.Type == SegmentType.Curve) curves++;
                if (s.GradePercent != 0) grades++;
            }
            Assert.AreEqual(2, curves);
            Assert.AreEqual(1, grades);
        }

        [Test]
        public void GetSegmentAt_FindsSegmentByDistance()
        {
            var track = LoadTestLine();
            Assert.AreEqual(0, track.GetSegmentIndexAt(0));
            Assert.AreEqual(0, track.GetSegmentIndexAt(799.9));
            Assert.AreEqual(1, track.GetSegmentIndexAt(800));   // granița aparține segmentului următor
            Assert.AreEqual(2, track.GetSegmentIndexAt(1500));
            Assert.AreEqual(4, track.GetSegmentIndexAt(3000));  // capătul final = ultimul segment
            Assert.AreEqual(1.5, track.GetSegmentAt(1500).GradePercent, 1e-9);
            Assert.AreEqual(1200.0, track.GetSegmentAt(1500).StartMeters, 1e-9);
        }

        [Test]
        public void GetSegmentAt_OutsideTrack_Throws()
        {
            var track = LoadTestLine();
            Assert.Throws<ArgumentOutOfRangeException>(() => track.GetSegmentAt(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => track.GetSegmentAt(3000.1));
        }

        [TestCase("{ not json", "JSON invalid")]
        [TestCase("[]", "obiect")]
        [TestCase("{ \"name\": \"x\" }", "segments")]
        [TestCase("{ \"segments\": [] }", "goală")]
        [TestCase("{ \"segments\": [ { \"speedLimitKmh\": 80, \"type\": \"straight\" } ] }", "lengthMeters")]
        [TestCase("{ \"segments\": [ { \"lengthMeters\": \"lung\", \"speedLimitKmh\": 80, \"type\": \"straight\" } ] }", "număr")]
        [TestCase("{ \"segments\": [ { \"lengthMeters\": 100, \"speedLimitKmh\": 80, \"type\": \"zigzag\" } ] }", "zigzag")]
        [TestCase("{ \"segments\": [ { \"lengthMeters\": -5, \"speedLimitKmh\": 80, \"type\": \"curve\" } ] }", "> 0")]
        public void FromJson_Invalid_ThrowsClearError(string json, string expectedInMessage)
        {
            var ex = Assert.Throws<TrackFormatException>(() => TrackLayout.FromJson(json));
            StringAssert.Contains(expectedInMessage, ex.Message);
        }

        [Test]
        public void FromJson_GradeIsOptional()
        {
            var track = TrackLayout.FromJson("{ \"segments\": [ { \"lengthMeters\": 100, \"speedLimitKmh\": 80, \"type\": \"curve\" } ] }");
            Assert.AreEqual(0.0, track.Segments[0].GradePercent);
            Assert.AreEqual(SegmentType.Curve, track.Segments[0].Type);
        }
    }
}

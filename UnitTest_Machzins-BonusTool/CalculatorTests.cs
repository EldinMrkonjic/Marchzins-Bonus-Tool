using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Marchzins.Tests
{
    [TestClass]
    public class FormulaAndEdgeCaseTests
    {
        [TestInitialize]
        public void SetupCulture()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
        }

        private static (decimal brutto, decimal tax, decimal netto) Calc(
            decimal capital, decimal ratePct, decimal taxPct, int days)
        {
            decimal brutto = capital * ratePct / 100m * days / 360m;
            decimal tax = brutto * taxPct / 100m;
            decimal netto = brutto - tax;
            return (brutto, tax, netto);
        }

        // Alle numerischen DataRow-Werte als double angeben und im Test zu decimal casten
        [DataTestMethod]
        // capital, rate%, tax%, days, expBrutto, expTax, expNetto
        [DataRow(10000.0, 1.50, 35.0, 180, 75.00, 26.25, 48.75)]
        [DataRow(0.0, 1.50, 35.0, 180, 0.00, 0.00, 0.00)]
        [DataRow(10000.0, 0.00, 35.0, 180, 0.00, 0.00, 0.00)]
        [DataRow(10000.0, 5.00, 0.0, 360, 500.00, 0.00, 500.00)]
        [DataRow(10000.0, 5.00, 100.0, 360, 500.00, 500.00, 0.00)]
        public void Marchzins_Formula_IsCorrect(
            double capital, double ratePct, double taxPct, int days,
            double expBrutto, double expTax, double expNetto)
        {
            var (brutto, tax, netto) = Calc(
                (decimal)capital, (decimal)ratePct, (decimal)taxPct, days);

            Assert.AreEqual((decimal)expBrutto, brutto);
            Assert.AreEqual((decimal)expTax, tax);
            Assert.AreEqual((decimal)expNetto, netto);
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(365)] // 360er Bankusance → 365 Tage anteilig
        public void Marchzins_Formula_HandlesDayEdges(int days)
        {
            var (brutto, tax, netto) = Calc(12345.67m, 2.25m, 35m, days);
            Assert.IsTrue(brutto >= 0m);
            Assert.IsTrue(tax >= 0m);
            Assert.AreEqual(brutto - tax, netto);
        }

        [TestMethod]
        public void No_File_System_SideEffects()
        {
            int before = System.IO.Directory.GetFiles(Environment.CurrentDirectory).Length;
            _ = Calc(1000m, 1.5m, 35m, 30);
            int after = System.IO.Directory.GetFiles(Environment.CurrentDirectory).Length;
            Assert.AreEqual(before, after);
        }
    }
}

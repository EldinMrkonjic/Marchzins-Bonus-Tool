using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Marchzins.Tests
{
    [TestClass]
    public class InputValidationTests
    {
        [TestInitialize]
        public void SetupCulture()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
        }

        // === Zahlen-Parsing: Beispiele, die unter InvariantCulture + NumberStyles.Any sicher TRUE sind ===
        [DataTestMethod]
        [DataRow("10000", 10000.0)]
        [DataRow("1.50", 1.50)]
        [DataRow("0", 0.0)]
        [DataRow("1,50", 150.00)] // ',' wird als Tausendertrennzeichen interpretiert → 150
        [DataRow("1,.50", 1.50)] // ',' wird ignoriert → 1.50
        public void DecimalParsing_InvariantCulture_Valid_And_Value(string text, double expected)
        {
            bool ok = decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var value);
            Assert.IsTrue(ok, $"Expected valid parse for '{text}'");
            Assert.AreEqual((decimal)expected, value, $"Parsed value mismatch for '{text}'");
        }

        // === Zahlen-Parsing: Beispiele, die unter InvariantCulture + NumberStyles.Any sicher FALSE sind ===
        // (keine Abhängigkeit von Gruppierungs-/Tausenderregeln)
        [DataTestMethod]
        [DataRow("1..50")]    // zwei Dezimalpunkte
        [DataRow("1.50.0")]   // mehrere Dezimalpunkte
        [DataRow("-+1.50")]   // doppelte Vorzeichen
        [DataRow("1 2 3")]    // Leerzeichen mitten in der Zahl (kein erlaubtes Gruppierungszeichen)
        [DataRow("1 000,50")] // gemischte, kulturfremde Trennzeichen (SPACE + ',' als Dezimal)
        [DataRow("NaN")]      // nicht numerisch
        [DataRow("abc")]      // nicht numerisch
        public void DecimalParsing_InvariantCulture_Invalid(string text)
        {
            bool ok = decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out _);
            Assert.IsFalse(ok, $"Expected invalid parse for '{text}'");
        }

        // === Geburtstag strikt dd.MM (wie die UI prüft) ===
        [DataTestMethod]
        [DataRow("14.09")]
        [DataRow("01.01")]
        [DataRow("28.02")] // sicher gültig in jedem Jahr
        public void BirthdayParsing_DDMM_Valid(string ddMM)
        {
            bool ok = DateTime.TryParseExact(ddMM, "dd.MM", CultureInfo.InvariantCulture,
                                             DateTimeStyles.None, out _);
            Assert.IsTrue(ok, $"Expected valid dd.MM parse for '{ddMM}'");
        }

        [DataTestMethod]
        [DataRow("14-09")]       // falscher Trenner
        [DataRow("2025-09-14")]  // Jahr nicht erlaubt
        [DataRow("xx.yy")]       // Nonsens
        [DataRow("31.04")]       // April hat 30 Tage
        [DataRow("29.02")]       // ohne Jahr → Jahr 0001 (kein Schaltjahr) → false
        public void BirthdayParsing_DDMM_Invalid(string ddMM)
        {
            bool ok = DateTime.TryParseExact(ddMM, "dd.MM", CultureInfo.InvariantCulture,
                                             DateTimeStyles.None, out _);
            Assert.IsFalse(ok, $"Expected invalid dd.MM parse for '{ddMM}'");
        }
    }
}

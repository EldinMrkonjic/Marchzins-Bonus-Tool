// Program.cs
// dotnet add package Terminal.Gui

using System;
using System.Collections.Generic;
using System.Globalization;
using Terminal.Gui;

namespace Marchzins
{
    class Program
    {
        // --- Language dictionaries ---
        static readonly Dictionary<string, string> LabelsDE = new()
        {
            ["title"] = "Goldstein & Klaster Bank AG - Marchzins-Bonus Tool",
            ["capital"] = "Sparkapital (CHF):",
            ["rate"] = "Zinssatz (%):",
            ["tax"] = "Steuer (%):",
            ["bday"] = "Geburtstag:",
            ["calc"] = "[Berechnen]",
            ["reset"] = "[Neue Berechnung]",
            ["lang"] = "[Sprache: DE | EN]",
            ["result"] = "Ergebnis",
            ["days"] = "Tage seit Geburtstag:",
            ["brutto"] = "Bruttozins:      CHF",
            ["steuer"] = "Steuer:          CHF",
            ["netto"] = "Nettozins:       CHF",
            ["err_num"] = "Bitte gültige Zahlen eingeben.",
            ["err_bir"] = "Bitte Geburtstag im Format DD.MM eingeben."
        };

        static readonly Dictionary<string, string> LabelsEN = new()
        {
            ["title"] = "Goldstein & Klaster Bank AG - March Interest Bonus Tool",
            ["capital"] = "Capital (CHF):",
            ["rate"] = "Interest rate (%):",
            ["tax"] = "Tax (%):",
            ["bday"] = "Birthday:",
            ["calc"] = "[Calculate]",
            ["reset"] = "[New Calculation]",
            ["lang"] = "[Language: EN | DE]",
            ["result"] = "Result",
            ["days"] = "Days since birthday:",
            ["brutto"] = "Gross interest:  CHF",
            ["steuer"] = "Tax:             CHF",
            ["netto"] = "Net interest:    CHF",
            ["err_num"] = "Please enter valid numbers.",
            ["err_bir"] = "Please enter birthday as DD.MM."
        };

        static void ApplyLanguage(Dictionary<string, string> L,
            Label title, Label lblK, Label lblR, Label lblT, Label lblB,
            Button btnCalc, Button btnReset, Button btnLang, FrameView frame,
            Label lblDays, Label lblBrutto, Label lblTax, Label lblNetto)
        {
            title.Text = L["title"];
            lblK.Text = L["capital"];
            lblR.Text = L["rate"];
            lblT.Text = L["tax"];
            lblB.Text = L["bday"];
            btnCalc.Text = L["calc"];
            btnReset.Text = L["reset"];
            btnLang.Text = L["lang"];
            frame.Title = L["result"];
            lblDays.Text = L["days"];
            lblBrutto.Text = L["brutto"];
            lblTax.Text = L["steuer"];
            lblNetto.Text = L["netto"];
        }

        static void Main()
        {
            Application.Init();

            // --- Dark mode palette ---
            Colors.Base.Normal = Application.Driver.MakeAttribute(Color.White, Color.Black);
            Colors.Base.Focus = Application.Driver.MakeAttribute(Color.Black, Color.Gray);
            Colors.Base.HotNormal = Application.Driver.MakeAttribute(Color.Cyan, Color.Black);
            Colors.Base.HotFocus = Application.Driver.MakeAttribute(Color.Black, Color.Cyan);
            Colors.Base.Disabled = Application.Driver.MakeAttribute(Color.DarkGray, Color.Black);
            Colors.Menu.Normal = Colors.Base.Normal;
            Colors.Menu.Focus = Colors.Base.Focus;
            Colors.Dialog.Normal = Colors.Base.Normal;
            Colors.Dialog.Focus = Colors.Base.Focus;

            var top = Application.Top;

            // Title
            var title = new Label("")
            {
                X = 0,
                Y = 0,
                Width = Dim.Fill(),
                TextAlignment = TextAlignment.Centered
            };
            top.Add(title);

            // Window
            var win = new Window() { X = 0, Y = 1, Width = Dim.Fill(), Height = Dim.Fill() };
            top.Add(win);

            // Inputs
            var lblK = new Label(2, 1, "");
            var inK = new TextField("0") { X = Pos.Right(lblK) + 1, Y = Pos.Top(lblK), Width = 20 };

            var lblR = new Label(2, 3, "");
            var inR = new TextField("1.50") { X = Pos.Right(lblR) + 1, Y = Pos.Top(lblR), Width = 10 };

            var lblT = new Label(2, 5, "");
            var inT = new TextField("35") { X = Pos.Right(lblT) + 1, Y = Pos.Top(lblT), Width = 10 };

            var lblB = new Label(2, 7, "");
            var inB = new TextField("DD.MM") { X = Pos.Right(lblB) + 1, Y = Pos.Top(lblB), Width = 10 };

            win.Add(lblK, inK, lblR, inR, lblT, inT, lblB, inB);

            // Buttons
            var btnCalc = new Button(2, 9, "");
            var btnReset = new Button(18, 9, "");
            var btnLang = new Button(42, 9, ""); // acts like the language toggle
            win.Add(btnCalc, btnReset, btnLang);

            // Results frame
            var frame = new FrameView("") { X = 0, Y = 11, Width = Dim.Fill(), Height = 9 };
            win.Add(frame);

            var lblDays = new Label(2, 1, "");
            var outDays = new TextField("") { X = 26, Y = 1, Width = 8, ReadOnly = true };

            var lblBrutto = new Label(2, 3, "");
            var outBrutto = new TextField("") { X = 23, Y = 3, Width = 20, ReadOnly = true };

            var lblTax = new Label(2, 5, "");
            var outTax = new TextField("") { X = 23, Y = 5, Width = 20, ReadOnly = true };

            var lblNetto = new Label(2, 7, "");
            var outNetto = new TextField("") { X = 23, Y = 7, Width = 20, ReadOnly = true };

            // Ensure input fields are focusable (should be true by default, but be explicit)
            inK.CanFocus = true;
            inR.CanFocus = true;
            inT.CanFocus = true;
            inB.CanFocus = true;

            // Skip focus on read-only outputs inside the result frame
            outDays.CanFocus = false;
            outBrutto.CanFocus = false;
            outTax.CanFocus = false;
            outNetto.CanFocus = false;

            frame.Add(lblDays, outDays, lblBrutto, outBrutto, lblTax, outTax, lblNetto, outNetto);

            // Language state + apply initial language (German)
            bool german = true;
            ApplyLanguage(LabelsDE, title, lblK, lblR, lblT, lblB, btnCalc, btnReset, btnLang,
                          frame, lblDays, lblBrutto, lblTax, lblNetto);

            // --- Logic: calculation per your spec ---
            btnCalc.Clicked += () =>
            {
                var L = german ? LabelsDE : LabelsEN;

                if (!decimal.TryParse(inK.Text.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var capital) ||
                    !decimal.TryParse(inR.Text.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var ratePct) ||
                    !decimal.TryParse(inT.Text.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var taxPct))
                {
                    MessageBox.ErrorQuery("Fehler", L["err_num"], "OK");
                    return;
                }

                // Parse DD.MM (inputs stay the same regardless of language)
                if (!DateTime.TryParseExact(inB.Text.ToString(), "dd.MM",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var birthPartial))
                {
                    MessageBox.ErrorQuery("Fehler", L["err_bir"], "OK");
                    return;
                }

                var today = DateTime.Today;

                // Most recent birthday this year (or previous year if not passed yet).
                // Handle 29.02 on non-leap years by falling back to 28.02 (business rule choice).
                DateTime lastBirthday;
                try
                {
                    lastBirthday = new DateTime(today.Year, birthPartial.Month, birthPartial.Day);
                }
                catch (ArgumentOutOfRangeException)
                {
                    // e.g., 29 Feb on a non-leap year -> use 28 Feb
                    int day = (birthPartial.Month == 2 && birthPartial.Day == 29) ? 28 : birthPartial.Day;
                    lastBirthday = new DateTime(today.Year, birthPartial.Month, day);
                }

                if (lastBirthday > today)
                {
                    // Go to previous year; re-apply the 29.02 handling
                    try
                    {
                        lastBirthday = new DateTime(today.Year - 1, birthPartial.Month, birthPartial.Day);
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        int day = (birthPartial.Month == 2 && birthPartial.Day == 29) ? 28 : birthPartial.Day;
                        lastBirthday = new DateTime(today.Year - 1, birthPartial.Month, day);
                    }
                }

                int days = Math.Max(0, (today - lastBirthday).Days);

                var (brutto, tax, netto) = MarchzinsBonusCalculator.Calculate(capital, ratePct, taxPct, days);

                outDays.Text = days.ToString();
                outBrutto.Text = brutto.ToString("N2", CultureInfo.InvariantCulture);
                outTax.Text = tax.ToString("N2", CultureInfo.InvariantCulture);
                outNetto.Text = netto.ToString("N2", CultureInfo.InvariantCulture);
            };

            btnReset.Clicked += () =>
            {
                inK.Text = "0";
                inR.Text = "1.50";
                inT.Text = "35";
                inB.Text = "DD.MM";
                outDays.Text = outBrutto.Text = outTax.Text = outNetto.Text = "";
            };

            // Language toggle (button)
            btnLang.Clicked += () =>
            {
                german = !german;
                var dict = german ? LabelsDE : LabelsEN;
                ApplyLanguage(dict, title, lblK, lblR, lblT, lblB,
                              btnCalc, btnReset, btnLang, frame,
                              lblDays, lblBrutto, lblTax, lblNetto);
            };

            Application.Run();
            Application.Shutdown();
        }
    }

    public static class MarchzinsBonusCalculator
    {
        // 1) days since last birthday is provided by UI code
        // 2) Gross = capital * (rate% / 100) * (days / 360)
        // 3) Tax   = gross * (tax% / 100)
        // 4) Net   = gross - tax
        public static (decimal brutto, decimal tax, decimal netto)
            Calculate(decimal capital, decimal ratePct, decimal taxPct, int days)
        {
            decimal brutto = capital * ratePct / 100m * days / 360m;
            decimal tax = brutto * taxPct / 100m;
            decimal netto = brutto - tax;
            return (brutto, tax, netto);
        }
    }
}

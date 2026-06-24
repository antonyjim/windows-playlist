using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace WindowPlaylist.Drivers
{

    public static class ExcelDriver
    {
        private static dynamic? _excel;
        private static dynamic? _workbook;

        public static void Show(DesktopConfig config)
        {
            _excel ??= Activator.CreateInstance(Type.GetTypeFromProgID("Excel.Application")!);

            _excel.Visible = true;
            _excel.DisplayFullScreen = true;
            _excel.DisplayFormulaBar = false;

            try
            {
                _excel.ExecuteExcel4Macro("SHOW.TOOLBAR(\"Ribbon\",False)");
            }
            catch
            {
                // Excel is Excel. Sometimes it sulks.
            }

            CloseWorkbook();

            _workbook = _excel.Workbooks.Open(config.ResourceUri);

            if (!string.IsNullOrWhiteSpace(config.Sheet))
                _workbook.Worksheets[config.Sheet].Activate();

            if (!string.IsNullOrWhiteSpace(config.FocusName))
                FocusNamedCell(config.FocusName);
        }

        private static void FocusNamedCell(string focusName)
        {
            dynamic name = _workbook.Names.Item(focusName);

            dynamic target;

            try
            {
                target = name.RefersToRange;
            }
            catch
            {
                target = _excel.Evaluate(name.RefersTo);
            }

            target.Worksheet.Activate();
            target.Select();

            var row = (int)target.Row;
            var col = (int)target.Column;

            _excel.ActiveWindow.ScrollRow = Math.Max(1, row - 10);
            _excel.ActiveWindow.ScrollColumn = Math.Max(1, col - 5);
        }

        private static void CloseWorkbook()
        {
            if (_workbook == null)
                return;

            try
            {
                _workbook.Close(false);
            }
            catch
            {
            }

            _workbook = null;
        }
    }
}

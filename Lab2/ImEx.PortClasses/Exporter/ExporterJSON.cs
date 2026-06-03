using Microsoft.Win32;
using System.IO;
using System.Text.Json;

namespace Lab2.ImEx.PortClasses.Exporter
{
    public class ExporterJSON
    {
        private SessionData _session;

        public ExporterJSON(SessionData session)
        {
            _session = session;
        }

        public void Export()
        {
            string json = JsonSerializer.Serialize(_session,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

            SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Сохранить изображение",
                Filter = "JSON (*.json)|*.json",
                FileName = "session.json",
                DefaultExt = ".json",
                InitialDirectory = ""
            };

            dialog.ShowDialog();

            File.WriteAllText(dialog.FileName, json);
        }
    }
}

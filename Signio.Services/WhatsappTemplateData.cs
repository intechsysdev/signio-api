using Microsoft.Extensions.Options;
using Signio.Models.Gupshup;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Signio.Services
{
    public interface IWhatsappTemplateData
    {
        List<WhatsappTemplateE> GetAll(string tenant = null);
        WhatsappTemplateE Get(string tenant, string name);
        WhatsappTemplateE Save(WhatsappTemplateE template);
        bool Delete(string tenant, string name);
        int SaveRange(List<WhatsappTemplateE> templates);
    }

    /// <summary>
    /// Repositorio de plantillas de WhatsApp respaldado por un archivo json.
    /// Se administra desde los endpoints de api/v1/whatsapp/templates.
    /// </summary>
    public class WhatsappTemplateData : IWhatsappTemplateData
    {
        private static readonly object _lock = new object();

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        private readonly GupshupSettings _settings;

        public WhatsappTemplateData(IOptions<GupshupSettings> settings)
        {
            _settings = settings.Value;
        }

        /// <summary>
        /// Ruta del archivo de plantillas. Igual que ConfigCompanias.json se resuelve
        /// contra el directorio de trabajo; si alli no existe se intenta con el
        /// directorio de la aplicacion.
        /// </summary>
        private string FilePath
        {
            get
            {
                var file = string.IsNullOrWhiteSpace(_settings?.TemplatesFile)
                    ? "Data/WhatsappTemplates.json"
                    : _settings.TemplatesFile;

                if (Path.IsPathRooted(file))
                {
                    return file;
                }

                var current = Path.Combine(Directory.GetCurrentDirectory(), file);
                var baseDirectory = Path.Combine(AppContext.BaseDirectory, file);

                return !File.Exists(current) && File.Exists(baseDirectory) ? baseDirectory : current;
            }
        }

        public List<WhatsappTemplateE> GetAll(string tenant = null)
        {
            var templates = Read();

            if (!string.IsNullOrWhiteSpace(tenant))
            {
                templates = templates
                    .Where(x => string.Equals(x.Tenant, tenant, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return templates;
        }

        public WhatsappTemplateE Get(string tenant, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            var templates = Read();

            // Primero se busca la plantilla del tenant; si no existe se usa la plantilla global (sin tenant).
            return templates.FirstOrDefault(x => Matches(x, tenant, name))
                   ?? templates.FirstOrDefault(x => string.IsNullOrWhiteSpace(x.Tenant)
                                                    && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        public WhatsappTemplateE Save(WhatsappTemplateE template)
        {
            if (template == null || string.IsNullOrWhiteSpace(template.Name))
            {
                throw new ArgumentException("El nombre de la plantilla es obligatorio.");
            }

            lock (_lock)
            {
                var templates = Read();
                var current = templates.FirstOrDefault(x => Matches(x, template.Tenant, template.Name));

                template.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                if (current != null)
                {
                    templates.Remove(current);
                }

                templates.Add(template);
                Write(templates);
            }

            return template;
        }

        public int SaveRange(List<WhatsappTemplateE> templates)
        {
            if (templates == null || templates.Count == 0)
            {
                return 0;
            }

            var saved = 0;

            lock (_lock)
            {
                var current = Read();

                foreach (var template in templates.Where(x => x != null && !string.IsNullOrWhiteSpace(x.Name)))
                {
                    var existing = current.FirstOrDefault(x => Matches(x, template.Tenant, template.Name));
                    if (existing != null)
                    {
                        current.Remove(existing);
                    }

                    template.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    current.Add(template);
                    saved++;
                }

                Write(current);
            }

            return saved;
        }

        public bool Delete(string tenant, string name)
        {
            lock (_lock)
            {
                var templates = Read();
                var current = templates.FirstOrDefault(x => Matches(x, tenant, name));

                if (current == null)
                {
                    return false;
                }

                templates.Remove(current);
                Write(templates);
                return true;
            }
        }

        private static bool Matches(WhatsappTemplateE template, string tenant, string name)
        {
            return string.Equals(template.Name, name, StringComparison.OrdinalIgnoreCase)
                   && string.Equals(template.Tenant ?? string.Empty, tenant ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        }

        private List<WhatsappTemplateE> Read()
        {
            var path = FilePath;

            if (!File.Exists(path))
            {
                return new List<WhatsappTemplateE>();
            }

            var content = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(content))
            {
                return new List<WhatsappTemplateE>();
            }

            return JsonSerializer.Deserialize<List<WhatsappTemplateE>>(content, _jsonOptions)
                   ?? new List<WhatsappTemplateE>();
        }

        private void Write(List<WhatsappTemplateE> templates)
        {
            var path = FilePath;
            var folder = Path.GetDirectoryName(path);

            if (!string.IsNullOrWhiteSpace(folder) && !Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllText(path, JsonSerializer.Serialize(templates, _jsonOptions));
        }
    }
}

using System.Text;
using System.Text.Json;
using UmuturageApp.Models;

namespace UmuturageApp.Services
{
    public interface IExportService
    {
        Task<byte[]> ExportToCsvAsync(List<Issue> issues);
        Task<byte[]> ExportToJsonAsync(List<Issue> issues);
        Task<string> GenerateHtmlReportAsync(List<Issue> issues, DateTime fromDate, DateTime toDate);
    }

    public class ExportService : IExportService
    {
        public Task<byte[]> ExportToCsvAsync(List<Issue> issues)
        {
            var csv = new StringBuilder();

            // CSV Header
            csv.AppendLine("ID,Izina,Ibisobanuro,Icyiciro,Uko Bigenda,Watanze Raporo,Email,Telefone,Igihe Cyatanzwe,Igihe Cyahinduwe,Wahinduye");

            // CSV Data
            foreach (var issue in issues)
            {
                csv.AppendLine($"{issue.Id}," +
                             $"\"{EscapeCsvField(issue.Title)}\"," +
                             $"\"{EscapeCsvField(issue.Description)}\"," +
                             $"\"{issue.Category}\"," +
                             $"\"{GetStatusInKinyarwanda(issue.Status)}\"," +
                             $"\"{EscapeCsvField(issue.ReporterName)}\"," +
                             $"\"{issue.ReporterEmail}\"," +
                             $"\"{issue.ReporterPhone}\"," +
                             $"\"{issue.CreatedAt:dd/MM/yyyy HH:mm}\"," +
                             $"\"{issue.StatusChangedAt?.ToString("dd/MM/yyyy HH:mm") ?? ""}\"," +
                             $"\"{EscapeCsvField(issue.StatusChangedBy ?? "")}\"");
            }

            return Task.FromResult(Encoding.UTF8.GetBytes(csv.ToString()));
        }

        public Task<byte[]> ExportToJsonAsync(List<Issue> issues)
        {
            var exportData = issues.Select(issue => new
            {
                Id = issue.Id,
                Izina = issue.Title,
                Ibisobanuro = issue.Description,
                Icyiciro = issue.Category,
                UkoBigenda = GetStatusInKinyarwanda(issue.Status),
                WatanzeRaporo = issue.ReporterName,
                Email = issue.ReporterEmail,
                Telefone = issue.ReporterPhone,
                IgiheCyatanzwe = issue.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                IgiheCyahinduwe = issue.StatusChangedAt?.ToString("dd/MM/yyyy HH:mm"),
                Wahinduye = issue.StatusChangedBy,
                Ifoto = !string.IsNullOrEmpty(issue.AttachmentUrl)
            }).ToList();

            var json = JsonSerializer.Serialize(exportData, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            return Task.FromResult(Encoding.UTF8.GetBytes(json));
        }

        public Task<string> GenerateHtmlReportAsync(List<Issue> issues, DateTime fromDate, DateTime toDate)
        {
            var html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang='rw'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='UTF-8'>");
            html.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            html.AppendLine("<title>Raporo y'Ibibazo by'Umudugudu</title>");
            html.AppendLine("<style>");
            html.AppendLine(@"
                body { font-family: Arial, sans-serif; margin: 20px; }
                .header { text-align: center; margin-bottom: 30px; border-bottom: 2px solid #333; padding-bottom: 20px; }
                .summary { background-color: #f5f5f5; padding: 20px; border-radius: 8px; margin-bottom: 30px; }
                .stats { display: flex; justify-content: space-around; margin: 20px 0; }
                .stat-box { text-align: center; padding: 15px; background: white; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
                .stat-number { font-size: 2em; font-weight: bold; color: #007bff; }
                table { width: 100%; border-collapse: collapse; margin: 20px 0; }
                th, td { border: 1px solid #ddd; padding: 12px; text-align: left; }
                th { background-color: #f8f9fa; font-weight: bold; }
                .status-gishya { background-color: #fff3cd; }
                .status-bigenda { background-color: #d1ecf1; }
                .status-cyakemuwe { background-color: #d4edda; }
                .status-gifunze { background-color: #f8d7da; }
                .category-icon { font-size: 1.2em; margin-right: 5px; }
                @media print { body { margin: 0; } .no-print { display: none; } }
            ");
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");

            // Header
            html.AppendLine("<div class='header'>");
            html.AppendLine("<h1>🏘️ Raporo y'Ibibazo by'Umudugudu</h1>");
            html.AppendLine($"<p>Igihe: {fromDate:dd/MM/yyyy} - {toDate:dd/MM/yyyy}</p>");
            html.AppendLine($"<p>Yakoreshejwe: {DateTime.Now:dd/MM/yyyy HH:mm}</p>");
            html.AppendLine("</div>");

            // Summary Statistics
            var totalIssues = issues.Count;
            var newIssues = issues.Count(i => i.Status == "Gishya");
            var inProgressIssues = issues.Count(i => i.Status == "Kirimo gukurikiranwa");
            var resolvedIssues = issues.Count(i => i.Status == "Cyakemuwe");
            var closedIssues = issues.Count(i => i.Status == "Gifunze");

            html.AppendLine("<div class='summary'>");
            html.AppendLine("<h2>Incamake</h2>");
            html.AppendLine("<div class='stats'>");
            html.AppendLine($"<div class='stat-box'><div class='stat-number'>{totalIssues}</div><div>Ibibazo Byose</div></div>");
            html.AppendLine($"<div class='stat-box'><div class='stat-number'>{newIssues}</div><div>Bishya</div></div>");
            html.AppendLine($"<div class='stat-box'><div class='stat-number'>{inProgressIssues}</div><div>Bigenda</div></div>");
            html.AppendLine($"<div class='stat-box'><div class='stat-number'>{resolvedIssues}</div><div>Byakemuwe</div></div>");
            html.AppendLine("</div>");
            html.AppendLine("</div>");

            // Category breakdown
            var categoryStats = issues.GroupBy(i => i.Category)
                                    .Select(g => new { Category = g.Key, Count = g.Count() })
                                    .OrderByDescending(x => x.Count)
                                    .ToList();

            if (categoryStats.Any())
            {
                html.AppendLine("<div class='summary'>");
                html.AppendLine("<h3>Ibibazo hakurikijwe icyiciro</h3>");
                foreach (var cat in categoryStats)
                {
                    var icon = GetCategoryIcon(cat.Category);
                    html.AppendLine($"<p><span class='category-icon'>{icon}</span> {cat.Category}: <strong>{cat.Count}</strong></p>");
                }
                html.AppendLine("</div>");
            }

            // Issues Table
            if (issues.Any())
            {
                html.AppendLine("<h2>Ibibazo Byose</h2>");
                html.AppendLine("<table>");
                html.AppendLine("<thead>");
                html.AppendLine("<tr>");
                html.AppendLine("<th>ID</th>");
                html.AppendLine("<th>Izina</th>");
                html.AppendLine("<th>Icyiciro</th>");
                html.AppendLine("<th>Uko Bigenda</th>");
                html.AppendLine("<th>Watanze Raporo</th>");
                html.AppendLine("<th>Igihe</th>");
                html.AppendLine("</tr>");
                html.AppendLine("</thead>");
                html.AppendLine("<tbody>");

                foreach (var issue in issues.OrderByDescending(i => i.CreatedAt))
                {
                    var statusClass = issue.Status.ToLower() switch
                    {
                        "gishya" => "status-gishya",
                        "kirimo gukurikiranwa" => "status-bigenda",
                        "cyakemuwe" => "status-cyakemuwe",
                        "gifunze" => "status-gifunze",
                        _ => ""
                    };

                    html.AppendLine($"<tr class='{statusClass}'>");
                    html.AppendLine($"<td>#{issue.Id}</td>");
                    html.AppendLine($"<td>{System.Web.HttpUtility.HtmlEncode(issue.Title)}</td>");
                    html.AppendLine($"<td><span class='category-icon'>{GetCategoryIcon(issue.Category)}</span> {issue.Category}</td>");
                    html.AppendLine($"<td>{GetStatusInKinyarwanda(issue.Status)}</td>");
                    html.AppendLine($"<td>{System.Web.HttpUtility.HtmlEncode(issue.ReporterName)}</td>");
                    html.AppendLine($"<td>{issue.CreatedAt:dd/MM/yyyy}</td>");
                    html.AppendLine("</tr>");
                }

                html.AppendLine("</tbody>");
                html.AppendLine("</table>");
            }

            html.AppendLine("<div style='margin-top: 40px; padding-top: 20px; border-top: 1px solid #ddd; text-align: center; color: #666;'>");
            html.AppendLine("<p>Iyi raporo yakoreshejwe na sisitemu ya Umuturage</p>");
            html.AppendLine("</div>");

            html.AppendLine("</body>");
            html.AppendLine("</html>");

            return Task.FromResult(html.ToString());
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            return field.Replace("\"", "\"\"");
        }

        private string GetStatusInKinyarwanda(string status)
        {
            return status switch
            {
                "Gishya" => "Gishya",
                "Kirimo gukurikiranwa" => "Kirimo gukurikiranwa",
                "Cyakemuwe" => "Cyakemuwe",
                "Gifunze" => "Gifunze",
                _ => status
            };
        }

        private string GetCategoryIcon(string category)
        {
            return category switch
            {
                "Umuriro" => "⚡",
                "Amazi" => "💧",
                "Imihanda" => "🛣️",
                "Umutekano" => "🛡️",
                "Ubworoherane" => "🐄",
                "Ibindi" => "📝",
                _ => "❓"
            };
        }
    }
}
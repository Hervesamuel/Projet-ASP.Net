using GestionEmploiTemps.Web.Models.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GestionEmploiTemps.Web.Services
{
    public static class EmploiDuTempsPdfService
    {
        public static byte[] Generer(EmploiDuTempsVM vm)
        {
            // Licence Community QuestPDF (gratuite pour usage étudiant / petite structure)
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    // En-tête
                    page.Header().Column(col =>
                    {
                        col.Item().Text("Emploi du Temps")
                            .FontSize(18).Bold().FontColor(Colors.Blue.Darken3);

                        col.Item().Text(
                            $"Niveau : {vm.NomNiveauSelectionne} — Parcours : {vm.NomParcoursSelectionne}")
                            .FontSize(11).FontColor(Colors.Grey.Darken2);

                        col.Item().PaddingTop(5).LineHorizontal(1)
                            .LineColor(Colors.Blue.Darken3);
                    });

                    // Contenu : grille Horaire x Jours
                    page.Content().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80); // Horaire
                            foreach (var _ in vm.Jours)
                            {
                                columns.RelativeColumn();
                            }
                        });

                        // En-tête du tableau
                        table.Header(header =>
                        {
                            header.Cell().Element(EnTeteCell).Text("Horaire").Bold();
                            foreach (var jour in vm.Jours)
                            {
                                header.Cell().Element(EnTeteCell).Text(jour).Bold();
                            }
                        });

                        // Lignes = créneaux
                        foreach (var creneau in vm.Creneaux)
                        {
                            table.Cell().Element(HoraireCell).Text(
                                $"{creneau.HeureDebut:hh\\:mm} - {creneau.HeureFin:hh\\:mm}")
                                .SemiBold();

                            foreach (var jour in vm.Jours)
                            {
                                var seance = vm.GetSeance(jour, creneau.IdCreneau);

                                table.Cell().Element(ContenuCell).Column(col =>
                                {
                                    if (seance != null)
                                    {
                                        col.Item().Text(seance.Matiere?.Nom ?? "").Bold();
                                        col.Item().Text($"Salle : {seance.Salle?.Nom}")
                                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                                        col.Item().Text(
                                            $"{seance.Enseignant?.Prenom} {seance.Enseignant?.Nom}")
                                            .FontSize(8);
                                    }
                                });
                            }
                        }
                    });

                    // Pied de page
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Généré le ");
                        x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                    });
                });
            });

            return document.GeneratePdf();
        }

        private static IContainer EnTeteCell(IContainer container)
        {
            return container
                .Background(Colors.Blue.Darken3)
                .Padding(6)
                .DefaultTextStyle(x => x.FontColor(Colors.White));
        }

        private static IContainer HoraireCell(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten1)
                .Background(Colors.Grey.Lighten4)
                .Padding(6)
                .AlignMiddle();
        }

        private static IContainer ContenuCell(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten1)
                .Padding(6)
                .MinHeight(50);
        }
    }
}

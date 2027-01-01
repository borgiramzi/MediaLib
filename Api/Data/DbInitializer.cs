using Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MediaLibDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Utilisateur>>();

        await context.Database.MigrateAsync();

        string[] roles = ["Membre", "Bibliothecaire", "Admin"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await EnsureUserAsync(
            userManager,
            "membre@gmail.com",
            "Ab123456789#",
            "Gharbi",
            "Sami",
            "Membre"
        );
        await EnsureUserAsync(
            userManager,
            "bibliothecaire@gmail.com",
            "Ab123456789#",
            "Masmoudi",
            "Ines",
            "Bibliothecaire"
        );
        await EnsureUserAsync(
            userManager,
            "admin@gmail.com",
            "Ab123456789#",
            "Jaziri",
            "Nader",
            "Admin"
        );

        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Categorie>
            {
                new() { Libelle = "Philosophie" },
                new() { Libelle = "Psychologie" },
                new() { Libelle = "Économie" },
                new() { Libelle = "Sciences" },
                new() { Libelle = "Biographie" },
            };

            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
        }

        if (!await context.Auteurs.AnyAsync())
        {
            var auteurs = new List<Auteur>
            {
                new()
                {
                    Nom = "Descartes",
                    Prenom = "René",
                    Biographie = "Philosophe et mathématicien français, figure majeure de la philosophie moderne.",
                },
                new()
                {
                    Nom = "Nietzsche",
                    Prenom = "Friedrich",
                    Biographie = "Philosophe allemand connu pour ses réflexions sur la morale et la condition humaine.",
                },
                new()
                {
                    Nom = "Freud",
                    Prenom = "Sigmund",
                    Biographie = "Neurologue autrichien, fondateur de la psychanalyse.",
                },
                new()
                {
                    Nom = "Jung",
                    Prenom = "Carl Gustav",
                    Biographie = "Psychiatre suisse connu pour ses travaux sur l'inconscient collectif.",
                },
                new()
                {
                    Nom = "Smith",
                    Prenom = "Adam",
                    Biographie = "Économiste et philosophe écossais, auteur de La Richesse des nations.",
                },
                new()
                {
                    Nom = "Piketty",
                    Prenom = "Thomas",
                    Biographie = "Économiste français spécialisé dans l'étude des inégalités économiques.",
                },
                new()
                {
                    Nom = "Hawking",
                    Prenom = "Stephen",
                    Biographie = "Physicien britannique connu pour ses travaux sur les trous noirs et l'univers.",
                },
                new()
                {
                    Nom = "Darwin",
                    Prenom = "Charles",
                    Biographie = "Naturaliste britannique connu pour sa théorie de l'évolution par sélection naturelle.",
                },
                new()
                {
                    Nom = "Isaacson",
                    Prenom = "Walter",
                    Biographie = "Biographe américain connu pour ses ouvrages sur Steve Jobs et Albert Einstein.",
                },
                new()
                {
                    Nom = "Maurois",
                    Prenom = "André",
                    Biographie = "Écrivain français connu pour ses romans et ses biographies littéraires.",
                },
            };

            context.Auteurs.AddRange(auteurs);
            await context.SaveChangesAsync();
        }

        if (!await context.Livres.AnyAsync())
        {
            var categories = await context.Categories.OrderBy(c => c.Id).ToListAsync();
            var auteurs = await context.Auteurs.OrderBy(a => a.Id).ToListAsync();

            var livres = new List<Livre>();

            for (var i = 1; i <= 30; i++)
            {
                var auteur = auteurs[(i - 1) % auteurs.Count];
                var categorie = categories[(i - 1) % categories.Count];
                var totalCopies = (i % 4) + 2;
                var availableCopies = i % 6 == 0 ? 0 : totalCopies - (i % 2);

                var isbn = $"978000000{i:D4}";

                livres.Add(
                    new Livre
                    {
                        Titre = $"Livre MediaLib #{i:D2}",
                        ISBN = isbn,
                        Resume =
                            $"Résumé du livre #{i:D2} classé dans la catégorie {categorie.Libelle}.",
                        AnneePublication = 1950 + (i * 2),
                        NombreExemplaires = totalCopies,
                        NombreDisponibles = availableCopies,
                        CouvertureUrl = null,
                        AuteurId = auteur.Id,
                        CategorieId = categorie.Id,
                    }
                );
            }

            context.Livres.AddRange(livres);
            await context.SaveChangesAsync();
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<Utilisateur> userManager,
        string email,
        string password,
        string nom,
        string prenom,
        string role
    )
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            if (!await userManager.IsInRoleAsync(existing, role))
            {
                await userManager.AddToRoleAsync(existing, role);
            }
            return;
        }

        var user = new Utilisateur
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nom = nom,
            Prenom = prenom,
            DateInscription = DateTime.UtcNow,
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(
                $"Erreur lors de la seeding de l'utilisateur '{email}': {errors}"
            );
        }

        await userManager.AddToRoleAsync(user, role);
    }
}

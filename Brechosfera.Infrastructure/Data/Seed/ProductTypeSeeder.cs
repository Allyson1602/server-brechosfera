using Brechosfera.Domain.Entities;
using Brechosfera.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Brechosfera.Infrastructure.Data.Seed;

public static class ProductTypeSeeder
{
    public static async Task SeedAsync(
        AppDbContext db,
        CancellationToken cancellationToken = default)
    {
        var productTypes = new[]
        {
            new ProductType("tshirt", "Camiseta", (EProductTypeCategory)1),
            new ProductType("shirt", "Camisa", (EProductTypeCategory)1),
            new ProductType("dressshirt", "Camisa social", (EProductTypeCategory)1),
            new ProductType("blouse", "Blusa", (EProductTypeCategory)1),
            new ProductType("top", "Blusinha", (EProductTypeCategory)1),
            new ProductType("tanktop", "Regata", (EProductTypeCategory)1),
            new ProductType("croptop", "Cropped", (EProductTypeCategory)1),
            new ProductType("sweatshirt", "Moletom", (EProductTypeCategory)1),
            new ProductType("coat", "Casaco", (EProductTypeCategory)1),
            new ProductType("jacket", "Jaqueta", (EProductTypeCategory)1),
            new ProductType("blazer", "Blazer", (EProductTypeCategory)1),
            new ProductType("cardigan", "Cardigã", (EProductTypeCategory)1),
            new ProductType("sweater", "Suéter", (EProductTypeCategory)1),
            new ProductType("knitwear", "Tricô", (EProductTypeCategory)1),
            new ProductType("vest", "Colete", (EProductTypeCategory)1),
            new ProductType("kimono", "Kimono", (EProductTypeCategory)1),
            new ProductType("bodysuit", "Body", (EProductTypeCategory)1),
            new ProductType("poloshirt", "Polo", (EProductTypeCategory)1),
            new ProductType("overcoat", "Sobretudo", (EProductTypeCategory)1),
            new ProductType("windbreaker", "Corta-vento", (EProductTypeCategory)1),
            new ProductType("denimjacket", "Jaqueta jeans", (EProductTypeCategory)1),
            new ProductType("leatherjacket", "Jaqueta de couro", (EProductTypeCategory)1),

            new ProductType("pants", "Calça", (EProductTypeCategory)2),
            new ProductType("jeans", "Calça jeans", (EProductTypeCategory)2),
            new ProductType("dresspants", "Calça social", (EProductTypeCategory)2),
            new ProductType("sweatpants", "Calça de moletom", (EProductTypeCategory)2),
            new ProductType("leggings", "Calça legging", (EProductTypeCategory)2),
            new ProductType("cargopants", "Calça cargo", (EProductTypeCategory)2),
            new ProductType("widelegpants", "Calça pantalona", (EProductTypeCategory)2),
            new ProductType("shorts", "Short", (EProductTypeCategory)2),
            new ProductType("bermudashorts", "Bermuda", (EProductTypeCategory)2),
            new ProductType("skirt", "Saia", (EProductTypeCategory)2),
            new ProductType("maxiskirt", "Saia longa", (EProductTypeCategory)2),
            new ProductType("miniskirt", "Saia curta", (EProductTypeCategory)2),
            new ProductType("midiskirt", "Saia midi", (EProductTypeCategory)2),

            new ProductType("dress", "Vestido", (EProductTypeCategory)3),
            new ProductType("maxidress", "Vestido longo", (EProductTypeCategory)3),
            new ProductType("minidress", "Vestido curto", (EProductTypeCategory)3),
            new ProductType("jumpsuit", "Macacão", (EProductTypeCategory)3),
            new ProductType("romper", "Macaquinho", (EProductTypeCategory)3),
            new ProductType("overalls", "Jardineira", (EProductTypeCategory)3),
            new ProductType("set", "Conjunto", (EProductTypeCategory)3),
            new ProductType("outfit", "Look completo", (EProductTypeCategory)3),
            new ProductType("suit", "Terno", (EProductTypeCategory)3),
            new ProductType("tuxedo", "Smoking", (EProductTypeCategory)3),

            new ProductType("underwear", "Roupa íntima", (EProductTypeCategory)4),
            new ProductType("panties", "Calcinha", (EProductTypeCategory)4),
            new ProductType("briefs", "Cueca", (EProductTypeCategory)4),
            new ProductType("bra", "Sutiã", (EProductTypeCategory)4),
            new ProductType("bralette", "Top íntimo", (EProductTypeCategory)4),
            new ProductType("socks", "Meia", (EProductTypeCategory)4),
            new ProductType("tights", "Meia-calça", (EProductTypeCategory)4),
            new ProductType("pantyhose", "Meia-calça fina", (EProductTypeCategory)4),
            new ProductType("pajamas", "Pijama", (EProductTypeCategory)4),
            new ProductType("nightgown", "Camisola", (EProductTypeCategory)4),
            new ProductType("robe", "Robe / roupão", (EProductTypeCategory)4),

            new ProductType("bikini", "Biquíni", (EProductTypeCategory)5),
            new ProductType("swimsuit", "Maiô", (EProductTypeCategory)5),
            new ProductType("swimbriefs", "Sunga", (EProductTypeCategory)5),
            new ProductType("swimshorts", "Short de banho", (EProductTypeCategory)5),
            new ProductType("beachcoverup", "Saída de praia", (EProductTypeCategory)5),
            new ProductType("sarong", "Canga", (EProductTypeCategory)5),

            new ProductType("sportswear", "Roupa esportiva", (EProductTypeCategory)6),
            new ProductType("activewear", "Roupa fitness", (EProductTypeCategory)6),
            new ProductType("sportsbra", "Top fitness", (EProductTypeCategory)6),
            new ProductType("workoutleggings", "Legging fitness", (EProductTypeCategory)6),
            new ProductType("workoutshorts", "Short fitness", (EProductTypeCategory)6),
            new ProductType("sportstshirt", "Camiseta esportiva", (EProductTypeCategory)6),
            new ProductType("trackjacket", "Jaqueta esportiva", (EProductTypeCategory)6),
            new ProductType("trackpants", "Calça esportiva", (EProductTypeCategory)6),
            new ProductType("tracksuit", "Agasalho", (EProductTypeCategory)6),
            new ProductType("sportsuniform", "Uniforme esportivo", (EProductTypeCategory)6),

            new ProductType("shoes", "Sapato", (EProductTypeCategory)7),
            new ProductType("sneakers", "Tênis", (EProductTypeCategory)7),
            new ProductType("sandals", "Sandália", (EProductTypeCategory)7),
            new ProductType("flipflops", "Chinelo", (EProductTypeCategory)7),
            new ProductType("boots", "Bota", (EProductTypeCategory)7),
            new ProductType("combatboots", "Coturno", (EProductTypeCategory)7),
            new ProductType("highheels", "Salto alto", (EProductTypeCategory)7),
            new ProductType("flats", "Sapatilha", (EProductTypeCategory)7),
            new ProductType("loafers", "Mocassim", (EProductTypeCategory)7),
            new ProductType("mules", "Mule", (EProductTypeCategory)7),
            new ProductType("clogs", "Tamanco", (EProductTypeCategory)7),
            new ProductType("flatsandals", "Rasteirinha", (EProductTypeCategory)7),
            new ProductType("dressshoes", "Sapato social", (EProductTypeCategory)7),

            new ProductType("bag", "Bolsa", (EProductTypeCategory)8),
            new ProductType("backpack", "Mochila", (EProductTypeCategory)8),
            new ProductType("wallet", "Carteira", (EProductTypeCategory)8),
            new ProductType("belt", "Cinto", (EProductTypeCategory)8),
            new ProductType("cap", "Boné", (EProductTypeCategory)8),
            new ProductType("hat", "Chapéu", (EProductTypeCategory)8),
            new ProductType("beanie", "Gorro", (EProductTypeCategory)8),
            new ProductType("neckerchief", "Lenço", (EProductTypeCategory)8),
            new ProductType("scarf", "Cachecol", (EProductTypeCategory)8),
            new ProductType("glasses", "Óculos", (EProductTypeCategory)8),
            new ProductType("sunglasses", "Óculos de sol", (EProductTypeCategory)8),
            new ProductType("watch", "Relógio", (EProductTypeCategory)8),
            new ProductType("necklace", "Colar", (EProductTypeCategory)8),
            new ProductType("bracelet", "Pulseira", (EProductTypeCategory)8),
            new ProductType("earrings", "Brinco", (EProductTypeCategory)8),
            new ProductType("ring", "Anel", (EProductTypeCategory)8),
            new ProductType("tie", "Gravata", (EProductTypeCategory)8),
            new ProductType("bowtie", "Gravata borboleta", (EProductTypeCategory)8)
        };

        var existingKeys = (await db.ProductType
            .Select(x => x.Key)
            .ToListAsync(cancellationToken))
            .ToHashSet();

        var missingProductTypes = productTypes
            .Where(x => !existingKeys.Contains(x.Key))
            .ToList();

        if (missingProductTypes.Count == 0)
        {
            return;
        }

        db.ProductType.AddRange(missingProductTypes);

        await db.SaveChangesAsync(cancellationToken);
    }
}
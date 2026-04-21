using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class DistrictConfiguration : IEntityTypeConfiguration<District>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Name).IsRequired().HasMaxLength(50);
        builder.Property(d => d.CityId).IsRequired();

        builder.HasOne(i => i.City)
          .WithMany(c => c.Districts)
          .HasForeignKey(i => i.CityId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(

             // ================== ISTANBUL (34) ==================
             new District { Id = 1001, Name = "Adalar", CityId = 34 },
             new District { Id = 1002, Name = "Arnavutköy", CityId = 34 },
             new District { Id = 1003, Name = "Ataşehir", CityId = 34 },
             new District { Id = 1004, Name = "Avcılar", CityId = 34 },
             new District { Id = 1005, Name = "Bağcılar", CityId = 34 },
             new District { Id = 1006, Name = "Bahçelievler", CityId = 34 },
             new District { Id = 1007, Name = "Bakırköy", CityId = 34 },
             new District { Id = 1008, Name = "Başakşehir", CityId = 34 },
             new District { Id = 1009, Name = "Bayrampaşa", CityId = 34 },
             new District { Id = 1010, Name = "Beşiktaş", CityId = 34 },
             new District { Id = 1011, Name = "Beykoz", CityId = 34 },
             new District { Id = 1012, Name = "Beylikdüzü", CityId = 34 },
             new District { Id = 1013, Name = "Beyoğlu", CityId = 34 },
             new District { Id = 1014, Name = "Büyükçekmece", CityId = 34 },
             new District { Id = 1015, Name = "Çatalca", CityId = 34 },
             new District { Id = 1016, Name = "Çekmeköy", CityId = 34 },
             new District { Id = 1017, Name = "Esenler", CityId = 34 },
             new District { Id = 1018, Name = "Esenyurt", CityId = 34 },
             new District { Id = 1019, Name = "Eyüpsultan", CityId = 34 },
             new District { Id = 1020, Name = "Fatih", CityId = 34 },
             new District { Id = 1021, Name = "Gaziosmanpaşa", CityId = 34 },
             new District { Id = 1022, Name = "Güngören", CityId = 34 },
             new District { Id = 1023, Name = "Kadıköy", CityId = 34 },
             new District { Id = 1024, Name = "Kağıthane", CityId = 34 },
             new District { Id = 1025, Name = "Kartal", CityId = 34 },
             new District { Id = 1026, Name = "Küçükçekmece", CityId = 34 },
             new District { Id = 1027, Name = "Maltepe", CityId = 34 },
             new District { Id = 1028, Name = "Pendik", CityId = 34 },
             new District { Id = 1029, Name = "Sancaktepe", CityId = 34 },
             new District { Id = 1030, Name = "Sarıyer", CityId = 34 },
             new District { Id = 1031, Name = "Silivri", CityId = 34 },
             new District { Id = 1032, Name = "Sultanbeyli", CityId = 34 },
             new District { Id = 1033, Name = "Sultangazi", CityId = 34 },
             new District { Id = 1034, Name = "Şile", CityId = 34 },
             new District { Id = 1035, Name = "Şişli", CityId = 34 },
             new District { Id = 1036, Name = "Tuzla", CityId = 34 },
             new District { Id = 1037, Name = "Ümraniye", CityId = 34 },
             new District { Id = 1038, Name = "Üsküdar", CityId = 34 },
             new District { Id = 1039, Name = "Zeytinburnu", CityId = 34 },

             // ================== ANKARA (6) ==================
             new District { Id = 2001, Name = "Altındağ", CityId = 6 },
             new District { Id = 2002, Name = "Çankaya", CityId = 6 },
             new District { Id = 2003, Name = "Etimesgut", CityId = 6 },
             new District { Id = 2004, Name = "Keçiören", CityId = 6 },
             new District { Id = 2005, Name = "Mamak", CityId = 6 },
             new District { Id = 2006, Name = "Sincan", CityId = 6 },
             new District { Id = 2007, Name = "Yenimahalle", CityId = 6 },
             new District { Id = 2008, Name = "Gölbaşı", CityId = 6 },
             new District { Id = 2009, Name = "Polatlı", CityId = 6 },
             new District { Id = 2010, Name = "Beypazarı", CityId = 6 },

             // ================== IZMIR (35) ==================
             new District { Id = 3001, Name = "Aliağa", CityId = 35 },
             new District { Id = 3002, Name = "Balçova", CityId = 35 },
             new District { Id = 3003, Name = "Bayındır", CityId = 35 },
             new District { Id = 3004, Name = "Bayraklı", CityId = 35 },
             new District { Id = 3005, Name = "Bornova", CityId = 35 },
             new District { Id = 3006, Name = "Buca", CityId = 35 },
             new District { Id = 3007, Name = "Çeşme", CityId = 35 },
             new District { Id = 3008, Name = "Çiğli", CityId = 35 },
             new District { Id = 3009, Name = "Dikili", CityId = 35 },
             new District { Id = 3010, Name = "Foça", CityId = 35 },
             new District { Id = 3011, Name = "Gaziemir", CityId = 35 },
             new District { Id = 3012, Name = "Güzelbahçe", CityId = 35 },
             new District { Id = 3013, Name = "Karabağlar", CityId = 35 },
             new District { Id = 3014, Name = "Karşıyaka", CityId = 35 },
             new District { Id = 3015, Name = "Kemalpaşa", CityId = 35 },
             new District { Id = 3016, Name = "Konak", CityId = 35 },
             new District { Id = 3017, Name = "Menemen", CityId = 35 },
             new District { Id = 3018, Name = "Narlıdere", CityId = 35 },
             new District { Id = 3019, Name = "Seferihisar", CityId = 35 },
             new District { Id = 3020, Name = "Selçuk", CityId = 35 },
             new District { Id = 3021, Name = "Tire", CityId = 35 },
             new District { Id = 3022, Name = "Torbalı", CityId = 35 },
             new District { Id = 3023, Name = "Urla", CityId = 35 },

             // ================== KOCAELI (41) ==================
             new District { Id = 4001, Name = "Başiskele", CityId = 41 },
             new District { Id = 4002, Name = "Çayırova", CityId = 41 },
             new District { Id = 4003, Name = "Darıca", CityId = 41 },
             new District { Id = 4004, Name = "Derince", CityId = 41 },
             new District { Id = 4005, Name = "Dilovası", CityId = 41 },
             new District { Id = 4006, Name = "Gebze", CityId = 41 },
             new District { Id = 4007, Name = "Gölcük", CityId = 41 },
             new District { Id = 4008, Name = "İzmit", CityId = 41 },
             new District { Id = 4009, Name = "Kandıra", CityId = 41 },
             new District { Id = 4010, Name = "Karamürsel", CityId = 41 },
             new District { Id = 4011, Name = "Kartepe", CityId = 41 },
             new District { Id = 4012, Name = "Körfez", CityId = 41 }
        );
    }
}

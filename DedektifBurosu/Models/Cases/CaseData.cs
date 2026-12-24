using System.Collections.Generic;

namespace DedektifBurosu.Models.Cases
{
    public static class CaseData
    {
        public static List<CaseModel> AllCases = new List<CaseModel>
        {
            new CaseModel
            {
                Id = 1,
                Title = "Kilitli Oda",
                Description = "Bir malikânede işlenen esrarengiz cinayet. Çalışma odasının kapısı içeriden kilitli.",
                Image = "/images/LockedRoom.jpe",
                Status = "AÇIK",
                Priority = "YÜKSEK"
            },

            new CaseModel
            {
                Id = 2,
                Title = "Kayıp Tablo",
                Description = "Değerli bir tablo, sıkı güvenlik önlemlerine rağmen ortadan kayboldu.",
                Image = "/images/kayiptabloo.jpe",
                Status = "AÇIK",
                Priority = "ORTA"
            },

            new CaseModel
            {
                Id = 3,
                Title = "Son Tren",
                Description = "Gece seferindeki bir tren yolcusunun gizemli kayboluşu.",
                Image = "/images/sontren.jpe",
                Status = "AÇIK",
                Priority = "YÜKSEK"
            },

            new CaseModel
            {
                Id = 4,
                Title = "Sessiz Tanık",
                Description = "Bir olayın tek tanığı konuşmayı reddediyor.",
                Image = "/images/sessizztanik.jpe",
                Status = "AÇIK",
                Priority = "DÜŞÜK"
            },

            new CaseModel
            {
                Id = 5,
                Title = "Kırık Saat",
                Description = "Eski bir evde bulunan durmuş bir saat, çözülmemiş bir olayın izlerini taşıyor.",
                Image = "/images/brokenclockk.jpe",
                Status = "AÇIK",
                Priority = "ORTA"
            }
        };
    }
}
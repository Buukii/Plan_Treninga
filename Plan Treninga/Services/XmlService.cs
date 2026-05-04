using Plan_Treninga.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using System.IO;

namespace Plan_Treninga.Services
{
    public class XmlService
    {
        private readonly string treninziPath = HttpContext.Current.Server.MapPath("~/App_Data/treninzi.xml");
        private readonly string korisniciPath = HttpContext.Current.Server.MapPath("~/App_Data/korisnici.xml");

        public void RegistrujKorisnika(Korisnik k)
        {
            XDocument doc = File.Exists(korisniciPath) ? XDocument.Load(korisniciPath) : new XDocument(new XElement("Korisnici"));
            doc.Root.Add(new XElement("Korisnik",
                new XElement("KorisnickoIme", k.KorisnickoIme),
                new XElement("Lozinka", k.Lozinka)
            ));
            doc.Save(korisniciPath);
        }

        public bool ProveriKorisnika(string username, string password)
        {
            if (!File.Exists(korisniciPath)) return false;
            XDocument doc = XDocument.Load(korisniciPath);
            return doc.Root.Elements("Korisnik").Any(x => (string)x.Element("KorisnickoIme") == username && (string)x.Element("Lozinka") == password);
        }

        public List<Trening> UcitajSve()
        {
            XDocument doc = XDocument.Load(treninziPath);
            return doc.Root.Elements("Trening").Select(x => new Trening
            {
                Id = (int)x.Element("Id"),
                NazivVezbe = (string)x.Element("NazivVezbe"),
                Kategorija = (string)x.Element("Kategorija"),
                Tezina = (int)x.Element("Tezina"),
                BrojPonavljanja = (int)x.Element("BrojPonavljanja")
            }).ToList();
        }

        public void Dodaj(Trening t)
        {
            XDocument doc = XDocument.Load(treninziPath);
            int noviId = doc.Root.Elements("Trening").Any()
                ? doc.Root.Elements("Trening").Max(x => (int)x.Element("Id")) + 1 : 1;

            doc.Root.Add(new XElement("Trening",
                new XElement("Id", noviId),
                new XElement("NazivVezbe", t.NazivVezbe),
                new XElement("Kategorija", t.Kategorija),
                new XElement("Tezina", t.Tezina),
                new XElement("BrojPonavljanja", t.BrojPonavljanja)
            ));
            doc.Save(treninziPath);
        }

        public void Obrisi(int id)
        {
            XDocument doc = XDocument.Load(treninziPath);
            doc.Root.Elements("Trening")
                .Where(x => (int)x.Element("Id") == id)
                .Remove();
            doc.Save(treninziPath);
        }

       
        public Trening UcitajPoId(int id)
        {
            return UcitajSve().FirstOrDefault(x => x.Id == id);
        }

        
        public void Izmeni(Trening izmenjen)
        {
            XDocument doc = XDocument.Load(treninziPath);
            var element = doc.Root.Elements("Trening")
                .FirstOrDefault(x => (int)x.Element("Id") == izmenjen.Id);

            if (element != null)
            {
                element.Element("NazivVezbe").Value = izmenjen.NazivVezbe;
                element.Element("Kategorija").Value = izmenjen.Kategorija;
                element.Element("Tezina").Value = izmenjen.Tezina.ToString();
                element.Element("BrojPonavljanja").Value = izmenjen.BrojPonavljanja.ToString();
                doc.Save(treninziPath);
            }
        }



    }
}